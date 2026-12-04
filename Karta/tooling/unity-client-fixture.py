"""Synthetic loopback fault fixture; no user data or reusable identity service."""
import argparse, hashlib, http.client, json, socket, threading, time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--port',type=int,required=True);p.add_argument('--api-port',type=int,required=True);p.add_argument('--result',required=True);args=p.parse_args()
state={'proxyPosts':0,'bodyHashes':[],'redirectTargetHits':0,'faultCalls':{}}
lock=threading.Lock()
def record():Path(args.result).write_text(json.dumps(state,indent=2),encoding='utf-8')
class Handler(BaseHTTPRequestHandler):
 def log_message(self,*args):pass
 def do_GET(self):self.handle_request()
 def do_POST(self):self.handle_request()
 def handle_request(self):
  try:
   if self.path=='/unexpected-redirect':
    with lock:state['redirectTargetHits']+=1;record()
    self.reply(500,b'{"error":"unexpected"}');return
   match=self.path.split('/')[3]
   with lock:state['faultCalls'][match]=state['faultCalls'].get(match,0)+1;record()
   if match=='demo-match':
    length=int(self.headers.get('Content-Length','0'))
    if length>4096:self.reply(413,b'{"error":"body_too_large"}');return
    body=self.rfile.read(length) if length else None
    connection=http.client.HTTPConnection('127.0.0.1',args.api_port,timeout=5)
    connection.request(self.command,self.path,body=body,headers={'Authorization':self.headers.get('Authorization',''),'Content-Type':'application/json'})
    response=connection.getresponse();content=response.read();status=response.status;connection.close()
    if self.command=='POST':
     with lock:
      state['proxyPosts']+=1;state['bodyHashes'].append(hashlib.sha256(body).hexdigest());record();drop=state['proxyPosts']==1
     if drop and status==200:
      self.connection.shutdown(socket.SHUT_RDWR);self.connection.close();return
    self.reply(status,content);return
   if match=='oversize':
    self.send_response(200);self.send_header('Content-Type','application/json');self.end_headers()
    for _ in range(12):self.wfile.write(b' '*2048);self.wfile.flush();time.sleep(.005)
    self.close_connection=True;return
   if match=='slow':
    self.send_response(200);self.send_header('Content-Type','application/json');self.send_header('Content-Length','100');self.end_headers();self.wfile.write(b'{');self.wfile.flush();time.sleep(2);self.wfile.write(b' '*99);return
   if match=='redirect':self.reply(302,b'{"error":"redirect"}',{'Location':f'http://127.0.0.1:{args.port}/unexpected-redirect'});return
   if match=='limited':self.reply(429,b'{"error":"rate_limited"}',{'Retry-After':'2'});return
   self.reply(404,b'{"error":"not_found"}')
  except (BrokenPipeError,ConnectionResetError,OSError):pass
 def reply(self,status,body,extra=None):
  self.send_response(status);self.send_header('Content-Type','application/json');self.send_header('Content-Length',str(len(body)))
  for k,v in (extra or {}).items():self.send_header(k,v)
  self.end_headers();self.wfile.write(body)
record();server=ThreadingHTTPServer(('127.0.0.1',args.port),Handler);server.daemon_threads=True;server.serve_forever()
