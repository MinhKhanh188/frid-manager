import { Injectable } from '@angular/core';
import { MILESTONE_STATUS_CONSTANT } from '@app/shared/common/contants/milestone-status-constant';
import { AppConsts } from '@shared/AppConsts';
import { Subject } from 'rxjs';

declare const XPMobileSDK: any;
declare const XPMobileSDKSettings: any;

@Injectable({ providedIn: 'root' })
export class MilestoneService {
  _appConst = AppConsts;
  public statusML = new Subject<number>();
  public isLogined = false;

  public _XPMobileSDK: any;
  _XPMobileSDKSettings: any;
  LoadMobileSdk = (window as any).LoadMobileSdk;

  private keepAlive?: any;
  private observerRef: any;

  private liveFallbackMap = new Map<string, {
    img: HTMLImageElement,
    conn: any,
    req: any,
    lastUrl?: string
  }>();

  private dbg(tag: string, payload?: any) {
    try { console.log(`[ML][${new Date().toISOString()}][${tag}]`, payload ?? ''); } catch { }
  }

  constructor() {
    this.LoadMobileSdk(() => {
      this.statusML.next(MILESTONE_STATUS_CONSTANT.InitSDKDone.value);
      this._XPMobileSDK = (window as any).XPMobileSDK;
      this._XPMobileSDKSettings = (window as any).XPMobileSDKSettings;

      if (this._XPMobileSDKSettings) {
        this._XPMobileSDKSettings.EnableConsoleLog = true;
        this._XPMobileSDKSettings.DirectStreaming = false;
        this._XPMobileSDKSettings.NoVideoTimeout = Math.max(15000, this._XPMobileSDKSettings.NoVideoTimeout || 0);
        this._XPMobileSDKSettings.supportsCHAP = false;
      }

      try {
        const libConn = (this._XPMobileSDK as any)?.library?.Connection;
        if (libConn && typeof libConn === 'object') {
          (libConn as any).webSocketBrowser = false;
        }
      } catch {
      }
      this.dbg('SDK_LOADED', {
        url: this._XPMobileSDKSettings?.MobileServerURL,
        direct: this._XPMobileSDKSettings?.DirectStreaming,
        noVideoTimeout: this._XPMobileSDKSettings?.NoVideoTimeout
      });

      this.connectToServer();
    });
  }

  private connectToServer() {
    if (this.observerRef) XPMobileSDK.removeObserver(this.observerRef);

    this.observerRef = {
      connectionStateChanged: (s: any) => this.dbg('connectionStateChanged', s),
      connectionDidConnect: (rs: any) => this.connectionDidConnect(rs),
      connectionFailedToConnect: (e: any) => this.dbg('connectionFailedToConnect', e),
      connectionDidLogIn: (rs: any) => this.connectionDidLogIn(rs),
      connectionFailedToLogIn: (rs: any) => this.connectionFailedToLogIn(rs),
      connectionLostConnection: (rs: any) => this.connectionLostConnection(rs),
      connectionProcessingDisconnect: () => this.dbg('connectionProcessingDisconnect'),
      connectionDidDisconnect: () => this.dbg('connectionDidDisconnect'),
    };
    XPMobileSDK.addObserver(this.observerRef);

    this._XPMobileSDKSettings.MobileServerURL = window.location.origin;

    this.dbg('CONNECT_CALL', { target: window.location.origin });
    XPMobileSDK.connect(window.location.origin);
  }

  private connectionDidConnect(rs: any) {
    this.dbg('connectionDidConnect', rs);
    this.statusML.next(MILESTONE_STATUS_CONSTANT.ConnectedServer.value);
    this.loginMileStone();
  }

  private connectionDidLogIn(rs: any) {
    this.dbg('connectionDidLogIn', rs);
    this.isLogined = true;
    this.statusML.next(MILESTONE_STATUS_CONSTANT.LoginSuccess.value);

    clearInterval(this.keepAlive);
    this.keepAlive = setInterval(() => {
      const t0 = Date.now();
      try {
        XPMobileSDK.LiveMessage(
          {},
          () => this.dbg('LIVE_OK', { latency: Date.now() - t0 }),
          (err: any) => this.dbg('LIVE_ERR', err)
        );
      } catch (ex) {
        this.dbg('LIVE_EX', String(ex));
      }
    }, 24000);
  }

  private connectionFailedToLogIn(rs: any) {
    this.dbg('connectionFailedToLogIn', rs);
    this.statusML.next(MILESTONE_STATUS_CONSTANT.ErrorLogin.value);
  }

  private connectionLostConnection(rs: any) {
    this.dbg('connectionLostConnection', rs);
    clearInterval(this.keepAlive);
    this.statusML.next(MILESTONE_STATUS_CONSTANT.CameraLostConnection.value);
  }

  private loginMileStone() {
    this.dbg('LOGIN_CALL', { user: this._appConst?.milestoneUser });
    this._XPMobileSDK.login(
      this._appConst.milestoneUser,
      this._appConst.milestonePass,
      'Basic',
      { SupportsAudioIn: 'Yes', SupportsAudioOut: 'Yes' }
    );
  }

  getCameras(): Promise<any[]> {
    return new Promise((resolve, reject) => {
      this._XPMobileSDK.getAllCameras(
        (cameras: any) => resolve(cameras),
        (err: any) => reject(err)
      );
    });
  }

  viewCameraWithId(container: HTMLElement, cameraId: string, onReady?: () => void) {
    this.stopLiveFallback(cameraId);
    try {
      Array.from(container.querySelectorAll('videos-stream')).forEach(
        (n: Element) => n.parentNode?.removeChild(n)
      );
    } catch { }
    const fireReady = () => {
      try {
        onReady && onReady();
      } catch { }
    };
    this.startLiveFallback(container, cameraId, fireReady);
  }


  private startLiveFallback(container: HTMLElement, cameraId: string, fireReady: () => void) {
    if (this.liveFallbackMap.has(cameraId)) return;

    this.dbg('LIVE_FALLBACK_START', { cameraId });

    try {
      Array.from(container.querySelectorAll('videos-stream'))
        .forEach((n: Element) => n.parentNode?.removeChild(n));
    } catch { }

    const img = document.createElement('img');
    img.style.width = '100%';
    img.style.height = '100%';
    img.style.objectFit = 'contain';
    img.alt = 'Live stream';

    container.appendChild(img);

    const params = {
      CameraId: cameraId,
      DestWidth: container.clientWidth || 640,
      DestHeight: container.clientHeight || 360,
      SignalType: 'Live',
      MethodType: 'Push',
      Fps: 15,
      ComprLevel: 75,
      KeyFramesOnly: 'No',
      RequestSize: 'Yes',
      StreamType: 'Transcoded',
    };

    const onFrame = (frame: any) => {
      if (frame && frame.dataSize > 0) {
        if (state.lastUrl) URL.revokeObjectURL(state.lastUrl);
        const url = URL.createObjectURL(frame.blob);
        state.lastUrl = url;
        img.src = url;
        fireReady();
      }
    };

    const onOpen = (vc: any) => {
      state.conn = vc;
      vc.addObserver({ videoConnectionReceivedFrame: onFrame });
      vc.open();
    };

    const req = this._XPMobileSDK.RequestStream(
      params,
      (videoConnection: any) => onOpen(videoConnection),
      (err: any) => this.dbg('LIVE_FALLBACK_ERR', err)
    );

    const state = { img, conn: null as any, req, lastUrl: undefined as string | undefined };
    this.liveFallbackMap.set(cameraId, state);
  }

  stopLiveFallback(cameraId: string) {
    const state = this.liveFallbackMap.get(cameraId);
    if (!state) return;
    try {
      if (state.conn) {
        state.conn.removeObserver?.();
        state.conn.close?.();
      }
      if (state.req) {
        this._XPMobileSDK.cancelRequest(state.req);
      }
      if (state.lastUrl) URL.revokeObjectURL(state.lastUrl);
      state.img.remove();
    } catch { }
    this.liveFallbackMap.delete(cameraId);
    this.dbg('LIVE_FALLBACK_STOP', { cameraId });
  }
  getLiveConnection(cameraId: string) {
    return this.liveFallbackMap.get(cameraId)?.conn;
  }
  public checkPtzSupport(cameraId: string): Promise<{ ptz: boolean; presets: boolean; raw: any }> {
    const asBool = (v: any) => String(v).toLowerCase() === 'yes' || v === true;

    return new Promise((resolve, reject) => {
      try {
        this._XPMobileSDK.getCameraCapabilities(
          cameraId,
          (caps: any) => {
            const ptz = asBool(caps?.PTZ ?? caps?.ptz);
            const presets = asBool(caps?.Presets ?? caps?.presets);
            resolve({ ptz, presets, raw: caps });
          },
          (err: any) => reject(err)
        );
      } catch (ex) {
        reject(ex);
      }
    });
  }
  public async waitForLogin(): Promise<void> {
    if (this.isLogined) return;
    await new Promise<void>((resolve, reject) => {
      const sub = this.statusML.subscribe((code) => {
        // Code LoginSuccess đã phát trong connectionDidLogIn
        if (code === MILESTONE_STATUS_CONSTANT.LoginSuccess.value) {
          sub.unsubscribe();
          resolve();
        }
      });
      // timeout nhẹ để tránh đợi vô hạn (dev)
      setTimeout(() => { try { sub.unsubscribe(); } catch { } resolve(); }, 10000);
    });
  }

  /** Trả URL snapshot để gán thẳng vào <img [src]> */
  public buildSnapshotUrl(cameraGuid: string, width = 1280, height = 720): string {
    const t = Date.now();
    // Đi qua dev proxy -> cùng origin -> không dính CORS / SameSite
    return `/XProtectMobile/Camera/${cameraGuid}/Snapshot?width=${width}&height=${height}&_=${t}`;
  }

  /** Fallback nếu server dùng endpoint 'Still' thay cho 'Snapshot' */
  public buildStillUrl(cameraGuid: string, width = 1280, height = 720): string {
    const t = Date.now();
    return `/XProtectMobile/Camera/${cameraGuid}/Still?width=${width}&height=${height}&_=${t}`;
  }
  public async getSnapshotOnce(cameraId: string, width = 1280, height = 720, timeoutMs = 5000): Promise<string> {
    // Đợi login (service của bạn đã emit LoginSuccess trong connectionDidLogIn)
    await new Promise<void>((resolve) => {
      if (this.isLogined) return resolve();
      const sub = this.statusML.subscribe(code => {
        // LoginSuccess do bạn đã phát sẵn
        if (code === MILESTONE_STATUS_CONSTANT.LoginSuccess.value) {
          sub.unsubscribe(); resolve();
        }
      });
      setTimeout(() => { try { sub.unsubscribe(); } catch { } resolve(); }, 10000);
    });

    return new Promise<string>((resolve, reject) => {
      const params = {
        CameraId: cameraId,
        DestWidth: width,
        DestHeight: height,
        SignalType: 'Live',
        MethodType: 'Push',
        Fps: 1,                // chỉ cần 1fps để bắt khung đầu
        ComprLevel: 80,
        KeyFramesOnly: 'Yes',  // ưu tiên I-frame cho ảnh đẹp
        RequestSize: 'Yes',
        StreamType: 'Transcoded',
      };

      let closed = false;
      let lastUrl: string | undefined;
      const cleanup = (vc?: any, req?: any) => {
        if (closed) return; closed = true;
        try { vc?.removeObserver?.(); vc?.close?.(); } catch { }
        try { if (req) XPMobileSDK.cancelRequest(req); } catch { }
      };

      const onFrame = (frame: any, vc: any, req: any) => {
        try {
          if (!frame || frame.dataSize <= 0) return;
          if (lastUrl) URL.revokeObjectURL(lastUrl);
          const url = URL.createObjectURL(frame.blob);
          lastUrl = url;
          cleanup(vc, req);           // đóng ngay sau khung đầu tiên
          resolve(url);               // trả về Blob URL để <img [src]> dùng
        } catch (e) {
          cleanup(vc, req);
          reject(e);
        }
      };

      const timer = setTimeout(() => {
        cleanup();
        reject(new Error('Timeout lấy snapshot'));
      }, timeoutMs);

      const req = XPMobileSDK.RequestStream(
        params,
        (vc: any) => {
          try {
            vc.addObserver({
              videoConnectionReceivedFrame: (f: any) => {
                clearTimeout(timer);
                onFrame(f, vc, req);
              }
            });
            vc.open();
          } catch (e) {
            clearTimeout(timer);
            cleanup(vc, req);
            reject(e);
          }
        },
        (err: any) => {
          clearTimeout(timer);
          cleanup();
          reject(err);
        }
      );
    });
  }
}
