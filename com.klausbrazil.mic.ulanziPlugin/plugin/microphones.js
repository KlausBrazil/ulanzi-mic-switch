const VIRTUAL = /virtual|steam streaming|droidcam|broadcast|voicemod|voicemeeter/i;

const ICONS = new Set(['microphone', 'headset', 'lapel', 'webcam']);

const isVirtual = device => VIRTUAL.test(`${device.name} ${device.adapter}`);

const iconName = (name, fallback) => (ICONS.has(name) ? name : fallback);

function slots({ micA, micB, iconA, iconB }) {
  const a = { id: micA, image: 'a', icon: iconName(iconA, 'microphone') };
  const b = { id: micB, image: 'b', icon: iconName(iconB, 'headset') };
  return a.id ? [a, b] : [b, { ...a, id: '' }];
}

export function pickTarget(devices, currentId, config) {
  const [first, second] = slots(config);
  if (!first.id) return { error: 'unset' };

  const find = id => devices.find(device => device.id === id && id !== currentId);

  if (currentId !== first.id) {
    const target = find(first.id) || find(second.id);
    return target ? { target } : { error: 'missing' };
  }
  if (second.id) {
    const target = find(second.id);
    return target ? { target } : { error: 'missing' };
  }
  const target = find(config.previousId)
    || devices.find(device => device.id !== currentId && !isVirtual(device));
  return target ? { target } : { error: 'missing' };
}

export function switchImage(devices, currentId, muted, config) {
  const all = slots(config);
  const current = all.find(slot => slot.id && slot.id === currentId);
  if (muted) return `muted-${current?.icon || 'microphone'}`;
  if (current) return `${current.image}-${current.icon}`;
  const [first] = all;
  if (!first.id) return 'unset';
  const available = all.some(slot => devices.some(device => device.id === slot.id));
  return available ? 'other' : `missing-${first.icon}`;
}
