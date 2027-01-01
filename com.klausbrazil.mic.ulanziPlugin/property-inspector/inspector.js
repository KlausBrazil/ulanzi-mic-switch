const action = new URLSearchParams(location.search).get('uuid') || 'com.klausbrazil.ulanzideck.mic.switch';
const field = id => document.getElementById(id);
const isSwitch = action.endsWith('.switch');

field('switch-settings').hidden = !isSwitch;
field('mute-help').hidden = isSwitch;

$UD.connect(action);
$UD.onConnected(() => $UD.sendToPlugin({ action: 'get' }));

function fillSelect(select, emptyLabel, devices, selected) {
  if (document.activeElement === select) return;
  select.replaceChildren(new Option(emptyLabel, ''));
  for (const { id, name } of devices) select.add(new Option(name, id));
  if (selected && !devices.some(({ id }) => id === selected)) {
    select.add(new Option($UD.t('disconnected'), selected));
  }
  select.value = selected || '';
}

$UD.onSendToPropertyInspector(({ payload } = {}) => {
  if (payload?.type !== 'microphones') return;
  const { devices, current, muted } = payload;
  const name = devices.find(({ id }) => id === current)?.name || $UD.t('none');
  field('current').innerText = muted ? `${name} (${$UD.t('muted')})` : name;
  fillSelect(field('micA'), $UD.t('choose'), devices, payload.micA);
  fillSelect(field('micB'), $UD.t('previous'), devices, payload.micB);
  for (const id of ['iconA', 'iconB']) {
    if (document.activeElement !== field(id)) field(id).value = payload[id];
  }
});

for (const id of ['micA', 'micB', 'iconA', 'iconB']) {
  field(id).addEventListener('change', ({ target }) => {
    $UD.sendToPlugin({ action: 'set', name: id, value: target.value });
  });
}
