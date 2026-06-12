import { Component, ElementRef, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import Stream from './stream';
import Template from './Template';
import { MILESTONE_STATUS_CONSTANT } from '../contants/milestone-status-constant';

const videoFormat: MediaDecodingConfiguration = {
  type: 'media-source',
  video: {
    contentType: 'video/mp4; codecs="avc1.640028"',
    width: 1920,
    height: 1080,
    bitrate: 2646242,
    framerate: 30,
  },
};
const CLEAR_VIDEO_RESTARTS = 20000; // in ms.

@Component({
  selector: 'video-stream',
  templateUrl: './video-stream.component.html',
  styleUrls: ['./video-stream.component.css'],
})
export class VideoStreamComponent implements OnInit, OnDestroy {
  @Input() cameraId: string;
  @Input() width: string;
  @Input() height: string;
  @Input() CameraStatus: number | undefined;

  @ViewChild('videoPlayer', { read: ElementRef, static: true }) videoPlayer: ElementRef;
  @ViewChild('grabFrameImg', { read: ElementRef, static: true }) grabFrameImg: ElementRef;
  @ViewChild('message', { read: ElementRef, static: true }) message: ElementRef;
  @ViewChild('BoxErrorInfo', { read: ElementRef, static: true }) BoxErrorInfo: ElementRef;

  public onStreamReady: (videoConnection?: any) => void;
  public onUpdateTime: (timespan?: any) => void;
  shadow: any;
  status: any;

  numberOfStreamRestarts: number;
  clearNumberOfRestarts: any;
  videoStuck: any;
  support: any;
  stream: Stream;
  containerResizeTimeout: NodeJS.Timeout;
  public videoId: any;
  public name: any;
  isPlayVideo = true;
  public signalType = '';
  _MILESTONE_STATUS_CONSTANT = MILESTONE_STATUS_CONSTANT;

  arrObs = [];

  subcribeErrorStreamStatus() {
    this.unSubcribeErrorStreamStatus();
    this.arrObs.push(
      this.stream.videoStatusObs.subscribe((x) => {
        this.status = x;
      }),
    );
  }
  unSubcribeErrorStreamStatus() {
    if (this.arrObs) {
      this.arrObs.forEach((item) => {
        item.unsubscribe();
      });
    }
    this.arrObs = [];
  }

  get isShowError() {
    const arrError = [MILESTONE_STATUS_CONSTANT.CameraLostConnection.value, MILESTONE_STATUS_CONSTANT.GetStreamError.value];
    if (arrError.includes(this.status)) {
      return true;
    }
    return false;
  }

  constructor() {
    this.checkDecodingSupported();
  }

  ngOnDestroy(): void {
    this.videoPlayer.nativeElement.src = '';
    this.grabFrameImg.nativeElement.src = '';
    this.destroy();
  }
  ngOnInit(): void {
    this.numberOfStreamRestarts = 0;
    this.clearNumberOfRestarts = null;
    this.videoStuck = false;
  }
  start(videoConnection) {
    if (videoConnection) {
      this.startStream(videoConnection);
    } else {
      this.startStream();
    }
  }
  async checkDecodingSupported() {
    let checkPromise = navigator.mediaCapabilities.decodingInfo(videoFormat);
    this.support = await checkPromise;
  }
  initStream(camId: any) {
    let videoElement = this.videoPlayer.nativeElement;
    let grabFrameImg = this.grabFrameImg.nativeElement;
    let msg = this.message.nativeElement;
    videoElement.src = '';
    grabFrameImg.src = '';
    if (this.isPlayVideo) {
      videoElement.style.display = 'block';
      grabFrameImg.style.display = 'none';
    } else {
      videoElement.style.display = 'none';
      grabFrameImg.style.display = 'block';
    }
    this.cameraId = camId;
    this.stream = new Stream(
      videoElement,
      grabFrameImg,
      msg,
      camId,
      this.height,
      this.width,
      this.numberOfStreamRestarts,
      this.isPlayVideo,
      this.signalType,
    );
    this.stream.onStreamError = this.onStreamError.bind(this);
    this.stream.onFallback = this.onFallback.bind(this);
    this.stream.onResize = this.onResize.bind(this);
    this.stream.onPlayerStarted = this.onPlayerStarted.bind(this);
    this.stream.onStreamReady = this.onStreamReady;
    this.stream.onRestartStream = this.onRestartStream.bind(this);
    this.stream.onStartVideoStuck = this.onBeginVideoStuck.bind(this);
    this.stream.onClearVideoStuck = this.onEndVideoStuck.bind(this);
    this.stream.onChangeStreamDataType = this.onChangeStreamDataType.bind(this);
    this.stream.updateTimespan = this.onUpdateTime;
    this.stream.start();
    this.subcribeErrorStreamStatus();
  }

  startStream(videoConnection?: any) {
    if (!this.stream) {
      let videoElement = this.videoPlayer.nativeElement;
      let grabFrameImg = this.grabFrameImg.nativeElement;
      let msg = this.message.nativeElement;
      if (this.isPlayVideo) {
        videoElement.style.display = 'block';
        grabFrameImg.style.display = 'none';
      } else {
        videoElement.style.display = 'none';
        grabFrameImg.style.display = 'block';
      }
      this.stream = new Stream(
        videoElement,
        grabFrameImg,
        msg,
        this.cameraId,
        this.height,
        this.width,
        this.numberOfStreamRestarts,
        this.isPlayVideo,
        this.signalType,
      );
      this.stream.onStreamError = this.onStreamError.bind(this);
      this.stream.onFallback = this.onFallback.bind(this);
      this.stream.onResize = this.onResize.bind(this);
      this.stream.onPlayerStarted = this.onPlayerStarted.bind(this);
      this.stream.onStreamReady = this.onStreamReady;
      this.stream.onRestartStream = this.onRestartStream.bind(this);
      this.stream.onStartVideoStuck = this.onBeginVideoStuck.bind(this);
      this.stream.onClearVideoStuck = this.onEndVideoStuck.bind(this);
      this.stream.onChangeStreamDataType = this.onChangeStreamDataType.bind(this);
      this.stream.updateTimespan = this.onUpdateTime;
      this.stream.start(videoConnection);
    } else {
      this.stream.start(videoConnection);
    }
  }

  onBeginVideoStuck(videoId) {
    this.videoStuck = true;
    // this.dispatchEvent(new CustomEvent('beginVideoStuck', { detail: { cameraId: this.cameraId, videoId: videoId } }));
  }

  onEndVideoStuck(videoId) {
    if (this.videoStuck) {
      this.videoStuck = false;
      // this.dispatchEvent(new CustomEvent('endVideoStuck', { detail: { cameraId: this.cameraId, videoId: videoId } }));
    }
  }

  onStreamError(error, response) {
    // this.dispatchEvent(new CustomEvent('errorConnect', { detail: { cameraId: this.cameraId, error: error, response: response } }));
  }

  onFallback(msg) {
    if (this.status !== 'destroyed') {
      // this.status = 'fallback';
      this.videoStuck = false;
      this.isPlayVideo = false;
      // this.dispatchEvent(new CustomEvent('fallback', { detail: { message: msg } }));
    }
  }

  onChangeStreamDataType(fragment) {
    // this.dispatchEvent(new CustomEvent('changeStreamDataType', { detail: { fragment: fragment } }));
    let videoElement = this.videoPlayer.nativeElement;
    let grabFrameImg = this.grabFrameImg.nativeElement;
    videoElement.style.display = 'none';
    grabFrameImg.style.display = 'block';
  }

  onResize(data, width, height) {
    // this.dispatchEvent(new CustomEvent('resize', { detail: { data: data, width: width, height: height } }));
  }

  onPlayerStarted(videoId) {
    // this.dispatchEvent(new CustomEvent('playerStarted', { detail: { cameraId: this.cameraId, videoId: videoId } }));
  }

  onRestartStream(isPlayVideo?: boolean) {
    if (isPlayVideo !== undefined) {
      this.isPlayVideo = isPlayVideo ?? true;
    }
    const connection: any = this.restartStream();
  }

  restartStream() {
    if (this.containerResizeTimeout) {
      clearTimeout(this.containerResizeTimeout);
      this.containerResizeTimeout = null;
    }

    this.numberOfStreamRestarts++;
    this.videoStuck = false;
    const videoConnection = this.stream.videoConnection;
    const keepConnection = videoConnection && !videoConnection.isClosed && navigator.onLine && this.isPlayVideo;
    if (keepConnection) {
      videoConnection.refresh();
    } else if (videoConnection) {
      videoConnection.close();
    }
    if (this.stream) {
      this.stream.destroy(keepConnection);
      this.stream = null;
    }

    const connection = keepConnection ? videoConnection : null;
    this.startStream(connection);

    if (this.clearNumberOfRestarts) {
      clearTimeout(this.clearNumberOfRestarts);
      this.clearNumberOfRestarts = null;
    }
    this.clearNumberOfRestarts = setTimeout(() => {
      this.numberOfStreamRestarts = 0;
      if (this.stream && this.stream.fallbackController) {
        this.stream.fallbackController.restartCount = 0;
      }
    }, CLEAR_VIDEO_RESTARTS);

    return connection;
  }

  attributeChangedCallback(name, oldValue, newValue) {
    if (oldValue === newValue) {
      return;
    }

    if (this.containerResizeTimeout) {
      clearTimeout(this.containerResizeTimeout);
      this.containerResizeTimeout = null;
    }

    this.containerResizeTimeout = setTimeout(() => {
      this.stream.onContainerResize({
        width: this.width,
        height: this.height,
      });
    }, 500);
  }

  connectedCallback() {
    if (this.status !== 'destroyed') {
      this.status = 'connected';
      // const template = new Template(this.name).get();
      // this.shadow.appendChild(template.content.cloneNode(true));
      // const itemSprin = document.getElementById('spin-live-view');
      // itemSprin.style.display = 'none';
    }
  }

  disconnectedCallback() {}
  changeSignalType(signalType: string) {
    if (signalType === 'Playback') {
      this.isPlayVideo = false;
    } else {
      this.isPlayVideo = true;
    }
    this.signalType = signalType;
    if (this.containerResizeTimeout) {
      clearTimeout(this.containerResizeTimeout);
      this.containerResizeTimeout = null;
    }

    this.numberOfStreamRestarts++;
    this.videoStuck = false;
    const videoConnection = this.stream.videoConnection;
    const keepConnection = false;
    if (videoConnection) {
      videoConnection.close();
    }
    if (this.stream) {
      this.stream.destroy(keepConnection);
      this.stream = null;
    }

    const connection = keepConnection ? videoConnection : null;
    this.startStream(connection);

    if (this.clearNumberOfRestarts) {
      clearTimeout(this.clearNumberOfRestarts);
      this.clearNumberOfRestarts = null;
    }
    this.clearNumberOfRestarts = setTimeout(() => {
      this.numberOfStreamRestarts = 0;
      if (this.stream && this.stream.fallbackController) {
        this.stream.fallbackController.restartCount = 0;
      }
    }, CLEAR_VIDEO_RESTARTS);

    return connection;
  }

  destroy(event?: any) {
    const keepVideoConnection = (event?.detail && event?.detail?.keepVideoConnection) || false;
    // this.status = 'destroyed';
    if (this.stream) {
      this.stream.destroy(keepVideoConnection);
    }
  }
}
