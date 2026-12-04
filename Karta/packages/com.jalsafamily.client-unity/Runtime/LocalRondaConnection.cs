using System;
using UnityEngine;
namespace Jalsa.Client.Unity
{
    // Opt-in composition only. No automatic connection, scene modification or replacement of local practice.
    public sealed class LocalRondaConnection : MonoBehaviour
    {
        private UnityLoopbackRondaTransport transport;
        public RondaClientSession Session {get;private set;}
        public void OpenLocalTestOnly(Uri endpoint,string syntheticSelector,string scope,string match,string supportedRuleset)
        {
            if(!isActiveAndEnabled)throw new InvalidOperationException("Connection component must be active.");
            Close();transport=new UnityLoopbackRondaTransport(endpoint,syntheticSelector);
            try {Session=new RondaClientSession(scope,match,supportedRuleset,transport);}
            catch {transport.Dispose();transport=null;throw;}
        }
        private void Update()=>transport?.Tick();
        public void Close(){Session?.Close();Session=null;transport?.Dispose();transport=null;}
        private void OnDisable()=>Close();
        private void OnDestroy()=>Close();
    }
}
