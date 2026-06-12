import { Injectable, Injector, NgZone } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { HubConnection } from '@microsoft/signalr';
import { UserServiceProxy } from '@shared/service-proxies/service-proxies';
import { LocalStorageService } from '@shared/utils/local-storage.service';
import { Subject, Subscription } from 'rxjs';
import { NotificationService } from '../ultil/notification.service';

@Injectable()
export class SignalrService extends AppComponentBase {
  hub: HubConnection;
  isConnected = false;
  IsConnectedSub = new Subject<boolean>();
  connection: any;
  constructor(
    injector: Injector,
    public _zone: NgZone,
    public userApi: UserServiceProxy,
    private _localStorageService: LocalStorageService,
    private _notificationService: NotificationService,
  ) {
    super(injector);
  }

  configureConnection(connection): void {
    // Set the common hub
    this.hub = connection;

    // Reconnect loop
    let reconnectTime = 5000;
    let tries = 1;
    let maxTries = 8;
    function start() {
      return new Promise(function (resolve, reject) {
        if (tries > maxTries) {
          reject();
        } else {
          connection
            .start()
            .then(resolve)
            .then(() => {
              reconnectTime = 5000;
              tries = 1;
            })
            .catch(() => {
              setTimeout(() => {
                start().then(resolve);
              }, reconnectTime);
              reconnectTime *= 2;
              tries += 1;
            });
        }
      });
    }

    // Reconnect if hub disconnects
    connection.onclose((e) => {
      this.isConnected = false;
      this.IsConnectedSub.next(false);
      if (e) {
        abp.log.debug('Connection closed with error: ' + e);
      } else {
        abp.log.debug('Disconnected');
      }

      start().then(() => {
        this.isConnected = true;
        this.IsConnectedSub.next(true);
      });
    });

    // Register to get notifications
    this.registerEvents(connection);
  }

  registerEvents(connection): void {
    connection.on('SendToClient', (message) => {
      abp.event.trigger('app.signalR.SendToClient', message);
    });
    connection.on('AnalyzeResult', (message) => {
      abp.event.trigger('app.signalR.AnalyzeResult', message);
    });
  }

  sendMessage(messageData, callback): void {
    if (!this.isConnected) {
      if (callback) {
        callback();
      }

      abp.notify.warn(this.l('IsNotConnectedWarning'));
      return;
    }

    this.hub
      .invoke('SendMessage', messageData)
      .then((result) => {
        if (result) {
          abp.notify.warn(result);
        }

        if (callback) {
          callback();
        }
      })
      .catch((error) => {
        abp.log.error(error);

        if (callback) {
          callback();
        }
      });
  }

  SendMessageToUser(messageData, callback): void {
    if (!this.isConnected) {
      if (callback) {
        callback();
      }
      abp.notify.warn(this.l('IsNotConnectedWarning'));
      return;
    }

    this.hub
      .invoke('SendMessageToUser', messageData)
      .then((result) => {
        if (result) {
          abp.notify.warn(result);
        }

        if (callback) {
          callback();
        }
      })
      .catch((error) => {
        abp.log.error(error);

        if (callback) {
          callback();
        }
      });
  }

  init(): void {
    this._zone.runOutsideAngular(() => {
      abp.signalr.connect();
      abp.signalr
        .startConnection(abp.appPath + 'signalr-common', (connection) => {
          this.connection = connection;
          this.configureConnection(connection);

          connection.on('SendToClient', (message) => {
            abp.event.trigger('app.signalR.SendToClient', message);
          });
          connection.on('ReceiverAIData', (message) => {
            abp.event.trigger('app.signalR.ReceiverAIData', message);
            this._notificationService.showCustom(message);
          });
        })
        .then(() => {
          this.isConnected = true;
          this.IsConnectedSub.next(true);
        });
    });
  }
}
