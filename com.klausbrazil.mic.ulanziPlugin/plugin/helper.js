import { spawn } from 'node:child_process';
import { EventEmitter } from 'node:events';
import path from 'node:path';
import { createInterface } from 'node:readline';
import { ROOT, log } from './store.js';

const EXECUTABLE = path.join(ROOT, 'helper', 'MicHelper.exe');
const MAX_RESTART_DELAY_MS = 60000;

export class MicHelper extends EventEmitter {
  constructor() {
    super();
    this.state = { devices: [], default: null, muted: false };
    this.ready = false;
    this.restartDelay = 2000;
  }

  start() {
    this.process = spawn(EXECUTABLE, [], { windowsHide: true, stdio: ['pipe', 'pipe', 'pipe'] });
    createInterface({ input: this.process.stdout }).on('line', line => this.receive(line));
    this.process.stdin.on('error', () => {});
    this.process.stderr.on('data', data => log('helper', data.toString()));
    this.process.on('error', err => {
      log('helper could not start', String(err));
      this.restart();
    });
    this.process.on('exit', code => {
      log('helper exited', code);
      this.restart();
    });
  }

  restart() {
    clearTimeout(this.timer);
    this.timer = setTimeout(() => this.start(), this.restartDelay);
    this.restartDelay = Math.min(this.restartDelay * 2, MAX_RESTART_DELAY_MS);
  }

  receive(line) {
    let message;
    try { message = JSON.parse(line); } catch { return; }
    if (message.type === 'error') {
      log('helper error', message.message);
      return;
    }
    if (message.type !== 'state') return;
    this.state = message;
    this.ready = true;
    this.restartDelay = 2000;
    this.emit('state');
  }

  send(line) {
    if (this.process?.stdin.writable) this.process.stdin.write(`${line}\n`);
  }

  setDefault(id) {
    this.send(`setdefault ${id}`);
  }

  toggleMute() {
    this.send('mute toggle');
  }
}
