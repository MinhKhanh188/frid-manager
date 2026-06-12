import { BehaviorSubject, Subject } from 'rxjs';
import Fallback from './fallback';
import VideoElement from './video';
import { MILESTONE_STATUS_CONSTANT } from '../contants/milestone-status-constant';

const destination: any = {};

const parameteres: any = {
  fragmentDurationMs: 350,
  streamType: 4,
  reuseConnection: true,
};

const BUFFER_TIME_SECONDS = 10;
declare const XPMobileSDK: any | undefined;
declare const XPMobileSDKSettings: any | undefined;

export default class Stream {
  videoStatusObs = new Subject();
  videoConnectionObserver: any;
  cameraId: any;
  queue: any[];
  canvas: HTMLCanvasElement;
  canvasContext: CanvasRenderingContext2D;
  videoWidth: number;
  width: any;
  height: any;
  liveEvents: number;
  bufferTimestampRemoved: number;
  firstIframeAdded: boolean;
  mediaSource: MediaSource;
  onStreamError: (error?: any, videoConnection?: any) => void;
  onStreamReady: (videoConnection?: any) => void;
  onReceiveFragment: (fragment: any) => void;
  onResize: (canvas: any, width: any, height: any) => void;
  onFallback: (msg?: any) => void;
  videoHeight: number;
  videoElement: VideoElement;
  fallbackController: Fallback;
  requestStream: any;
  onPlayerStarted: (videoConnection: any) => void;
  onRestartStream: (videoConnection?: any) => void;
  onStartVideoStuck: (videoConnection: any) => void;
  onChangeStreamDataType: (videoConnection: any) => void;
  videoConnection: any;
  buffer: SourceBuffer;
  fragmentHash: string | boolean;
  isPlayVideo = true;
  grabFrameCanvas: any;
  msgElement: any;
  signalType: any = 'Live';
  time: any;
  imageURL = '';
  playbackTimestamp: any;

  updateTimespan: (timespan: any) => void;
  constructor(videoElement, grabFrameCanvas, msg, cameraId, height, width, restartCount, isPlayVideo, signalType) {
    this.videoConnectionObserver = {
      videoConnectionReceivedFrame: this.receivedFragment.bind(this),
      videoConnectionError: this.videoConnectionError.bind(this),
    };
    this.signalType = signalType;
    this.cameraId = cameraId;
    this.queue = [];
    this.onStreamError = function () {};
    this.onStreamReady = function () {};
    this.onReceiveFragment = function () {};
    this.onResize = function () {};
    this.onFallback = function () {};
    this.onPlayerStarted = function () {};
    this.onRestartStream = function () {};
    this.onStartVideoStuck = function () {};
    this.onChangeStreamDataType = function () {};
    this.updateTimespan = function () {};

    this.canvas = document.createElement('canvas');
    this.canvasContext = this.canvas.getContext('2d');
    this.videoWidth = this.videoHeight = 0;
    this.width = width;
    this.height = height;
    this.grabFrameCanvas = grabFrameCanvas;
    this.msgElement = msg;
    this.liveEvents = 0;

    this.bufferTimestampRemoved = 0;
    this.firstIframeAdded = false;

    let params = {
      cameraId: cameraId,
      width: 1920,
      height: 1080,
      time: new Date().getTime(),
    };
    XPMobileSDK.getThumbnailByTime(params, this.getThumbnailCallback.bind(this), this.getThumbnailErrorCallback.bind(this));
    this.mediaSource = new MediaSource();
    this.mediaSource.addEventListener('sourceopen', this.onSourceOpen.bind(this), false);
    this.videoElement = new VideoElement(videoElement, this.mediaSource, cameraId);
    this.videoElement.onDestroy = this.destroy.bind(this);
    this.videoElement.onPlayerStarted = this.onVideoPlayerStarted.bind(this);
    this.videoElement.onPlayerEnded = this.onVideoPlayerEnded.bind(this);

    this.fallbackController = new Fallback(this.videoElement, restartCount);
    this.fallbackController.fallback = this.fallback.bind(this);
    this.fallbackController.onClearVideoStuck = this.onEndVideoStuck.bind(this);
    this.fallbackController.onStartVideoStuck = this.onBeginVideoStuck.bind(this);
    this.requestStream = null;
    this.isPlayVideo = isPlayVideo;
  }
  getThumbnailCallback(thumbnail, timestamp) {
    const imageBlob = this.b64toBlob(thumbnail, 'image/jpeg', 128);
    this.imageURL = window.URL.createObjectURL(imageBlob);
    this.grabFrameCanvas.src = this.imageURL;
  }

  b64toBlob(b64Data, contentType, sliceSize) {
    const byteCharacters = atob(b64Data);
    const byteArrays = [];

    for (let offset = 0; offset < byteCharacters.length; offset += sliceSize) {
      const slice = byteCharacters.slice(offset, offset + sliceSize);

      const byteNumbers = new Array(slice.length);
      for (let i = 0; i < slice.length; i++) {
        byteNumbers[i] = slice.charCodeAt(i);
      }

      const byteArray = new Uint8Array(byteNumbers);
      byteArrays.push(byteArray);
    }

    const blob = new Blob(byteArrays, { type: contentType });
    return blob;
  }

  getThumbnailErrorCallback(error) {}
  onBeginVideoStuck() {
    this.onStartVideoStuck(this.videoConnection && this.videoConnection.videoId);
  }

  onEndVideoStuck() {
    this.onClearVideoStuck(this.videoConnection && this.videoConnection.videoId);
  }
  onClearVideoStuck(arg0: any) {}

  onVideoPlayerStarted() {
    this.onPlayerStarted(this.videoConnection && this.videoConnection.videoId);
  }

  onVideoPlayerEnded() {
    this.onRestartStream();
  }

  onSourceOpen() {
    try {
      if (!this.buffer && this.mediaSource.readyState === 'open') {
        this.buffer = this.mediaSource.addSourceBuffer('video/mp4; codecs="avc1.640028"'); // avc1.420028 // avc1.640028

        this.buffer.mode = 'sequence';
        this.buffer.addEventListener('update', this.onBufferUpdate.bind(this));
      }
    } catch (e) {
      this.fallbackController.codeException(e);
      this.onRestartStream();
      return;
    }
  }

  onBufferUpdate(e) {
    this.videoElement.sync();
    try {
      if (this.queue.length > 0 && !this.buffer.updating) {
        try {
          this.buffer.appendBuffer(this.queue.shift());
        } catch (e) {}
      }
    } catch (e) {
      this.fallbackController.codeException(e);
      this.onRestartStream();
      return;
    }
  }

  onContainerResize(dstSize) {
    if (this.videoConnection) {
      XPMobileSDK.changeStream(this.videoConnection, {}, dstSize);
      this.width = dstSize.width;
      this.height = dstSize.height;
    }
  }

  start(videoConnection?: any) {
    this.videoStatusObs.next(MILESTONE_STATUS_CONSTANT.Start.value);
    destination.width = this.width || 670;
    destination.height = this.height || 380;

    this.fallbackController.onRestartStream = this.onRestartStream.bind(this);
    let signalType = this.signalType === undefined || this.signalType === '' ? 'Live' : this.signalType;
    if (videoConnection) {
      // if (!this.fallbackController.isDirectStreaminigSupported(videoConnection.request.parameters.StreamType)) {
      //     return;
      // }
      this.videoConnection = videoConnection;
      this.videoConnection.addObserver(this.videoConnectionObserver);
    } else if ((window as any).XPMobileSDK) {
      let paramsData: any = {
        CameraId: this.cameraId,
        DestWidth: 1920,
        DestHeight: 1080,
        SignalType: signalType,
        MethodType: 'Push',
        Fps: 15,
        ComprLevel: 70,
        KeyFramesOnly: 'No',
        RequestSize: 'Yes',
        FragmentDurationMs: 350,
        StreamType: 'FragmentedMP4',
      };
      if (!this.isPlayVideo || this.signalType === 'Playback') {
        paramsData = {
          CameraId: this.cameraId,
          DestWidth: 1920,
          DestHeight: 1080,
          SignalType: signalType,
          MethodType: 'Push',
          Fps: 15,
          ComprLevel: 70,
          KeyFramesOnly: 'No',
          RequestSize: 'Yes',
          FragmentDurationMs: 350,
          StreamType: 'Transcoded',
        };
      }
      this.requestStream = XPMobileSDK.RequestStream(paramsData, this.streamReady.bind(this), this.streamError.bind(this));
    }
  }

  receivedFragment(fragment) {
    if (fragment.blob) {
      if (this.imageURL) {
        window.URL.revokeObjectURL(this.imageURL);
      }
      this.imageURL = window.URL.createObjectURL(fragment.blob);
      this.grabFrameCanvas.src = this.imageURL;
      if (this.signalType === 'Playback' && fragment.timestamp.getTime() !== this.playbackTimestamp) {
        this.updateTimespan(fragment.timestamp);
        this.playbackTimestamp = fragment.timestamp;
      }
      this.onChangeStreamDataType(fragment);
      return;
    }
    // if (!this.buffer) {
    //     this.onRestartStream();
    //     return;
    // }
    this.fallbackController.addFragment(fragment); // we need to notify the fallback controller that we receive frames even that they are not of the supported data types
    if (!this.fallbackController.isDataTypeSupported(fragment)) {
      if (fragment.hasLiveInformation) {
        this.onErrorLiveStream(fragment.currentLiveEvents);
      }
      return;
    }

    if (fragment.dataSize > 0) {
      try {
        if (
          !this.buffer.updating &&
          this.buffer.timestampOffset - this.bufferTimestampRemoved - 10 /*remove buffer each 10 seconds or more*/ > BUFFER_TIME_SECONDS
        ) {
          this.buffer.remove(this.bufferTimestampRemoved, this.buffer.timestampOffset - BUFFER_TIME_SECONDS);
          this.bufferTimestampRemoved = this.buffer.timestampOffset - BUFFER_TIME_SECONDS;
        }
        // if (this.checkFragmetHash(fragment)) {
        //     return;
        // }

        if (this.buffer.updating || this.queue.length > 0) {
          this.queue.push(fragment.data);
        } else if (!this.firstIframeAdded && fragment.stream.hasKeyFrame) {
          this.buffer.appendBuffer(fragment.data);
          this.firstIframeAdded = true;
        } else if (this.firstIframeAdded && this.buffer.appendBuffer) {
          this.buffer.appendBuffer(fragment.data);
        }
        this.onReceiveFragment(fragment);
      } catch (e) {
        this.isPlayVideo = false;
        this.fallbackController.codeException(e);
        this.onRestartStream(false);
      }
    }
    if (fragment.hasLiveInformation) {
      this.onLiveEvents(fragment.currentLiveEvents);
    }
  }
  videoConnectionError() {
    this.onRestartStream();
  }
  drawCanvas(canvas, img) {
    let ratio = canvas.height / img.height;
    let ratioWidth = canvas.width / img.width;
    let x = (canvas.width - img.width * ratio) / 2;
    let y = (canvas.height - img.height * ratio) / 2;
    canvas.mozImageSmoothingEnabled = false;
    canvas.imageSmoothingEnabled = false;
    canvas.webkitImageSmoothingEnabled = false;
    canvas.getContext('2d').clearRect(0, 0, canvas.width, canvas.height);
    canvas.getContext('2d').drawImage(img, 0, 0, canvas.width, canvas.height);
  }
  getSize(fragment) {
    if (
      this.canvasContext &&
      fragment.hasSizeInformation &&
      (this.videoWidth !== fragment.sizeInfo.destinationSize.width || this.videoHeight !== fragment.sizeInfo.destinationSize.height)
    ) {
      this.videoWidth = fragment.sizeInfo.destinationSize.width;
      this.videoHeight = fragment.sizeInfo.destinationSize.height;

      this.canvasContext.canvas.width = this.videoWidth;
      this.canvasContext.canvas.height = this.videoHeight;
      this.canvasContext.fillStyle = 'black';
      this.canvasContext.fillRect(0, 0, this.videoWidth, this.videoHeight);

      this.onResize(this.canvas.toDataURL(), this.videoWidth, this.videoHeight);
    }
  }

  checkFragmetHash(fragment) {
    if (!this.fragmentHash) {
      this.fragmentHash = this.createFragmentHash(fragment);
    } else if (this.fragmentHash !== this.createFragmentHash(fragment)) {
      this.onRestartStream();
      return true;
    }
    return false;
  }

  createFragmentHash(fragment) {
    if (fragment) {
      return (
        fragment.stream.profile +
        '-' +
        fragment.stream.level +
        '-' +
        fragment.sizeInfo.sourceSize.width +
        '-' +
        fragment.sizeInfo.sourceSize.height
      );
    }
    return false;
  }
  onErrorLiveStream(current) {
    // eslint-disable-next-line no-bitwise
    let changed = this.liveEvents ^ current;

    // eslint-disable-next-line no-bitwise
    if (changed & XPMobileSDK.library.ItemHeaderParser.LiveFlags.CameraConnectionLost) {
      // eslint-disable-next-line no-bitwise
      if (current & XPMobileSDK.library.ItemHeaderParser.LiveFlags.CameraConnectionLost) {
        this.videoStatusObs.next(MILESTONE_STATUS_CONSTANT.CameraLostConnection.value);
        // alert('Camera connection lost');
        this.onRestartStream();
      } else {
        this.msgElement.style.visibility = 'hidden';
      }
    } else {
      this.msgElement.style.visibility = 'hidden';
    }

    this.liveEvents = current;
  }

  onLiveEvents(current) {
    // eslint-disable-next-line no-bitwise
    let changed = this.liveEvents ^ current;

    // eslint-disable-next-line no-bitwise
    if (changed & XPMobileSDK.library.ItemHeaderParser.LiveFlags.CameraConnectionLost) {
      // eslint-disable-next-line no-bitwise
      if (current & XPMobileSDK.library.ItemHeaderParser.LiveFlags.CameraConnectionLost) {
        this.videoStatusObs.next(MILESTONE_STATUS_CONSTANT.CameraLostConnection.value);
        this.msgElement.style.visibility = 'visible';
        this.onRestartStream();
      } else {
        this.videoStatusObs.next(MILESTONE_STATUS_CONSTANT.GetStreamSuccess.value);
        this.msgElement.style.visibility = 'hidden';
      }
    } else {
      this.videoStatusObs.next(MILESTONE_STATUS_CONSTANT.GetStreamSuccess.value);
      this.msgElement.style.visibility = 'hidden';
    }

    this.liveEvents = current;
  }

  streamReady(videoConnection) {
    if (!this.videoConnection && !!this.cameraId) {
      this.videoConnection = videoConnection;
      this.videoConnection.addObserver(this.videoConnectionObserver);
      this.videoConnection.open();
    }

    this.requestStream = null;

    if (!this.cameraId) {
      videoConnection.close();
    }
    // this.videoStatusObs.next(MILESTONE_STATUS_CONSTANT.GetStreamSuccess.value);
    this.onStreamReady(videoConnection);
    this.onStreamReady = function () {};

    // this.fallbackController.setWaitingVideoTimeout();
  }

  streamError(error, response) {
    this.requestStream = null;
    this.onStreamError(error, response);
    if (error.code == 14) {
      this.videoStatusObs.next(MILESTONE_STATUS_CONSTANT.WrongParam.value);
    }
  }

  fallback(msg) {
    this.onFallback(msg);
  }

  destroy(keepVideoConnection?: any) {
    if (this.videoConnection) {
      this.videoConnection.removeObserver(this.videoConnectionObserver);
      if (!keepVideoConnection) {
        this.videoConnection.close();
        this.videoConnection = null;
      }
    }

    if (this.requestStream) {
      XPMobileSDK.cancelRequest(this.requestStream);
      this.requestStream = null;
    }

    this.videoElement.destroy(keepVideoConnection);
    this.fallbackController.destroy();

    this.mediaSource = null;
    this.buffer = null;

    this.canvas = null;
    this.canvasContext = null;
    this.cameraId = null;
  }
}
