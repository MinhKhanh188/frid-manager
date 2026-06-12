import {
  PermissionCheckerService,
  LocalizationService,
} from 'abp-ng2-module';
import { Component, Injector, OnDestroy } from '@angular/core';
import { AppConsts } from '@shared/AppConsts';
import { AppSessionService } from '@shared/common/session/app-session.service';
import { UiCustomizationSettingsDto } from '@shared/service-proxies/service-proxies';
import '@shared/service-proxies/tenant-login-info-dto-extensions';

export abstract class AppCustomBase {
  localizationSourceName = AppConsts.localization.defaultLocalizationSourceName;
  localization: LocalizationService;
  permission: PermissionCheckerService;
  appSession: AppSessionService;

  constructor(injector: Injector) {
    this.localization = injector.get(LocalizationService);
    this.permission = injector.get(PermissionCheckerService);
    this.appSession = injector.get(AppSessionService);
  }

  get currentTheme(): UiCustomizationSettingsDto {
    return this.appSession.theme;
  }

  get appLogoSkin(): string {
    if (this.currentTheme.isTopMenuUsed || this.currentTheme.isTabMenuUsed) {
      return this.currentTheme.baseSettings.layout.darkMode ? 'light' : 'dark';
    }

    return this.currentTheme.baseSettings.menu.asideSkin;
  }

  get containerClass(): string {
    if (this.appSession.theme.baseSettings.layout.layoutType === 'fluid') {
      return 'app-container container-fluid';
    } else if (
      this.appSession.theme.baseSettings.layout.layoutType === 'fixed' ||
      this.appSession.theme.baseSettings.layout.layoutType === 'fluid-xxl'
    ) {
      return 'app-container container-xxl';
    }

    return 'app-container container';
  }

  flattenDeep(array) {
    return array.reduce((acc, val) => (Array.isArray(val) ? acc.concat(this.flattenDeep(val)) : acc.concat(val)), []);
  }

  l(key: string, ...args: any[]): string {
    args.unshift(key);
    args.unshift(this.localizationSourceName);
    return this.ls.apply(this, args);
  }

  ls(sourcename: string, key: string, ...args: any[]): string {
    let localizedText = this.localization.localize(key, sourcename);

    if (!localizedText) {
      localizedText = key;
    }

    if (!args || !args.length) {
      return localizedText;
    }

    args.unshift(localizedText);
    return abp.utils.formatString.apply(this, this.flattenDeep(args));
  }

  isGranted(permissionName: string): boolean {
    return this.permission.isGranted(permissionName);
  }

  isGrantedAny(...permissions: string[]): boolean {
    if (!permissions) {
      return false;
    }

    for (const permission of permissions) {
      if (this.isGranted(permission)) {
        return true;
      }
    }

    return false;
  }

  s(key: string): string {
    return abp.setting.get(key);
  }
}
