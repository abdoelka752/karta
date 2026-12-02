# Patch 10.5.3 — Compact room chrome and purple tool controls

Install over **10.5.2**, after the user's screenshot and request to reduce visual icon sizes, the chat field and mic plus, and restore the purple tool buttons (not pale circles). Prior 10.5.2 ZIP contents match the retained workspace exactly. No new art or assets; retain Lucide import/fallback and existing approved invite-button PNG from 10.4.2.

## Design decisions (logical panel units)
- Shared room toolbar glyph default 24 → 20; header 54 → 48; cover 34. Existing toolbar hit area unchanged. Room chat pencil 21 → 16, send 19 → 16, personal mic 24 → 18, gift art 36 → 28. Footer 46 → 42; entry 42 → 36; native field 36 → 34. Footer action buttons 36 wide × 40 high with zero lateral margins to free composer width. Editing still hides external actions; no text font reduction, no change to focus/mention/native keyboard.
- Guest mic plus/lock 20 → 14; visible dot 38 → 30 and occupant portrait 32 → 26; **44 × 44 click target and existing two-row/horizontal scroll budgets retained**. Table corner/Ronda plus 24 → 16 only; player circles, game board and card art stay unchanged. Mic badge 19 → 15, glyph 12 → 10. Generic management-row icon 20 → 18, mic row icon 21 → 18, back chevron 20 → 16.
- Tools: exact previously shipped shadow-free purple invite-button artwork, white 18-unit outline; circle 44 → 36, tile 76 → 68, tabs 40 → 34; sheet budgets staff 236 → 220, basic 174 → 164 with existing independent scroll. Active lock/mute reuse same painter and skin with darker tint and icon/label change; no new redraw path. Both tabs use same tile. Preserve lock/background/role gates, visible labels, three columns, no duplicate actions.
- Existing mic hit areas deliberately retained; 36×40 footer buttons and logical panel units are not a claim of Android 48dp accessibility compliance. Verify real device touch and legibility, especially compact screen and long French labels. No new GeometryChangedEvent, no modifications to table sizing algorithm or existing sheet measurement policy.

## Research
Android touch target guidance: https://developer.android.com/guide/topics/ui/accessibility/apps (separate icon drawing size from hit area). Keep original accepted art and existing Unity USS background/9-slice properties.

## Verification
Static checks and nominal width arithmetic only; native capture assertions updated for compact mic and composer bounds and added purple tool skin/glyph assertions. Unity compilation, play mode, all locale/viewport render tests, touch, Android keyboard and APK NOT RUN. No runtime screenshot generated. Review the two Tools tabs, lock/unlock and mute/unmute, guest seats, table seats, composer focus/mention/send and the three locales at 360/390/430 before approval.
