import { Injectable } from '@angular/core';
import { MILESTONE_STATUS_CONSTANT } from '@app/shared/common/contants/milestone-status-constant';
import { AppConsts } from '@shared/AppConsts';
import { Subject } from 'rxjs';

declare const XPMobileSDK: any | undefined;
declare const XPMobileSDKSettings: any | undefined;
declare const LoginManager: any | undefined;
declare const Application: any | undefined;

@Injectable({ providedIn: 'root' })
export class MilestoneVideoService {
  _LoginManager = LoginManager;
  _Application = Application;
  _appConst = AppConsts;
  public _XPMobileSDK: any;
  _XPMobileSDKSettings: any;
  LoadMobileSdk = (window as any).LoadMobileSdk;
  public statusML = new Subject<number>();
  public isLogined = false;
  lastObserver: any;
  constructor() {
    this.LoadMobileSdk((rs: any) => {
      this.statusML.next(MILESTONE_STATUS_CONSTANT.InitSDKDone.value);
      this._XPMobileSDK = (window as any).XPMobileSDK;
      this._XPMobileSDKSettings = (window as any).XPMobileSDKSettings;
      this.connectToServer();
    });
  }

  connectToServer() {
    const selfFunc = this;
    if (this.lastObserver) {
      XPMobileSDK.removeObserver(this.lastObserver);
    }

    this.lastObserver = {
      connectionDidConnect: selfFunc.connectionDidConnect.bind(this),
      connectionDidLogIn: selfFunc.connectionDidLogIn.bind(this),
      connectionFailedToLogIn: selfFunc.connectionFailedToLogIn.bind(this),
      connectionLostConnection: selfFunc.connectionLostConnection.bind(this),
    };

    XPMobileSDK.addObserver(this.lastObserver);
    this._XPMobileSDKSettings.MobileServerURL = this._appConst.milestoneUrl ?? 'https://its-milestone.etc.vn:8082';
    this._XPMobileSDKSettings.supportsCHAP = false;
    XPMobileSDK.connect(this._appConst.milestoneUrl ?? 'https://its-milestone.etc.vn:8082');
  }

  connectionDidConnect(rs: any) {
    this.statusML.next(MILESTONE_STATUS_CONSTANT.ConnectedServer.value);
    this.loginMileStone();
  }
  connectionDidLogIn(rs: any) {
    this.isLogined = true;
    this.statusML.next(MILESTONE_STATUS_CONSTANT.LoginSuccess.value);
  }
  connectionFailedToLogIn(rs: any) {
    this.statusML.next(MILESTONE_STATUS_CONSTANT.ErrorLogin.value);
  }
  connectionLostConnection(rs: any) {
    this.statusML.next(MILESTONE_STATUS_CONSTANT.CameraLostConnection.value);
  }

  loginMileStone() {
    this._XPMobileSDK.login(this._appConst.milestoneUser, this._appConst.milestonePass, 'Basic', {
      SupportsAudioIn: 'Yes',
      SupportsAudioOut: 'Yes',
    });
  }

  viewCameraWithId(container: any, cameraId: any, funcReady: any) {
    let videoElement = document.createElement('videos-stream') as any;
    videoElement.cameraId = cameraId;
    videoElement.name = cameraId;
    // document.body.appendChild(videoElement);
    container.appendChild(videoElement);
    videoElement.dispatchEvent(new CustomEvent('start'));
    videoElement.classList.add('wid300px');
    videoElement.addEventListener('streamReady', (event: any) => {
      console.log('stream ready');
      if (funcReady) {
        funcReady();
      }
    });
    videoElement.addEventListener('beginVideoStuck', (event: any) => {
      console.log('beginVideoStuck');
    });
    videoElement.addEventListener('endVideoStuck', (event: any) => {
      console.log('endVideoStuck');
    });
    videoElement.addEventListener('videoConnectionError', (event: any) => {
      console.log('videoConnectionError');
    });

    videoElement.addEventListener('errorConnect', (event: any) => {
      console.log('errorConnect');
    });
    videoElement.addEventListener('playerStarted', (event: any) => {
      console.log('playerStarted');
    });
    videoElement.addEventListener('restartStream', (event: any) => {
      console.log('restartStream');
    });
    videoElement.addEventListener('fallback', (event: any) => {
      console.log('fallback');
      let player = event.target.shadow.lastElementChild.getElementsByClassName('player')[0];
      let errorMsg = document.createElement('div') as any;
      errorMsg.innerHTML = 'Could not start direct streaming.';
      player && player.parentNode.appendChild(errorMsg);
      player && player.parentNode.removeChild(player);
      errorMsg = null;
      player = null;
    });
  }
}
