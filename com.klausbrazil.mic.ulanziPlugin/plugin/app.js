import { UlanziDeck } from './deck.js';
import { MicHelper } from './helper.js';
import { t } from './i18n.js';
import { keyImage } from './images.js';
import { pickTarget, switchImage } from './microphones.js';
import { log, readData, writeData } from './store.js';

const PLUGIN = 'com.klausbrazil.ulanzideck.mic';
const SWITCH = `${PLUGIN}.switch`;
const MUTE = `${PLUGIN}.mute`;
const SETTINGS = ['micA', 'micB', 'iconA', 'iconB'];

const config = readData('config.json', {
  micA: '', micB: '', iconA: 'microphone', iconB: 'headset', previousId: '',
});
const deck = new UlanziDeck();
const helper = new MicHelper();
const keys = new Map();

function switchMicrophone() {
  if (!helper.ready) return;
  const { devices, default: currentId } = helper.state;
  const { target, error } = pickTarget(devices, currentId, config);
  if (error) {
    deck.toast(t(error === 'unset' ? 'toast-unset' : 'toast-missing'));
    return;
  }
  if (currentId && currentId !== config.micA && currentId !== config.micB) {
    config.previousId = currentId;
    writeData('config.json', config);
  }
  log('switching to', target.name);
  helper.setDefault(target.id);
}

function render(context) {
  const key = keys.get(context);
  if (!key || !helper.ready) return;
  const { devices, default: currentId, muted } = helper.state;
  const image = key.action === MUTE
    ? (muted ? 'muted-microphone' : 'other')
    : switchImage(devices, currentId, muted, config);
  if (key.shown === image) return;
  key.shown = image;
  deck.showImage(context, keyImage(image));
}

function updateInspector(context) {
  const { devices, default: currentId, muted } = helper.state;
  const payload = {
    type: 'microphones',
    devices: devices.map(({ id, name }) => ({ id, name })),
    current: currentId || '',
    muted,
    ...Object.fromEntries(SETTINGS.map(name => [name, config[name]])),
  };
  for (const target of context ? [context] : keys.keys()) deck.sendToInspector(target, payload);
}

function refresh() {
  for (const context of keys.keys()) render(context);
  updateInspector();
}

function addKey({ context, uuid }) {
  if (uuid !== SWITCH && uuid !== MUTE) return;
  keys.set(context, { action: uuid, shown: null });
  render(context);
  updateInspector(context);
}

helper.on('state', refresh);

deck.on('add', addKey);

deck.onPress({
  tap(event) {
    if (!keys.has(event.context)) addKey(event);
    if (event.uuid === SWITCH) switchMicrophone();
    else if (event.uuid === MUTE) helper.toggleMute();
  },
  hold() {
    helper.toggleMute();
  },
});

deck.on('setactive', ({ context, active }) => {
  const key = keys.get(context);
  if (!key || !active) return;
  key.shown = null;
  render(context);
});

deck.on('clear', ({ param }) => {
  for (const { context } of param || []) keys.delete(context);
});

deck.on('paramfromapp', ({ context }) => {
  if (keys.has(context)) updateInspector(context);
});

deck.on('sendToPlugin', ({ context, payload = {} }) => {
  if (payload.action === 'get') updateInspector(context);
  if (payload.action === 'set' && SETTINGS.includes(payload.name)) {
    config[payload.name] = String(payload.value || '').slice(0, 200);
    writeData('config.json', config);
    refresh();
  }
});

log('starting');
helper.start();
deck.connect(PLUGIN);
