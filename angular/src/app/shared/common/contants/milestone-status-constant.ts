export const MILESTONE_STATUS_CONSTANT: any = {
  InitSDKDone: {
    value: 1,
    label: 'MTS_InitSDKDone',
  },
  NotInitSDK: {
    value: 2,
    label: 'MTS_NotInitSDK',
  },
  ConnectedServer: {
    value: 90,
    label: 'MTS_ConnectedServer',
  },
  InitMileStone: {
    value: 3,
    label: 'MTS_InitMileStone',
  },
  Logining: {
    value: 4,
    label: 'MTS_Logining',
  },
  ErrorLogin: {
    value: 5,
    label: 'MTS_ErrorLogin',
  },
  LoginSuccess: {
    value: 6,
    label: 'MTS_LoginSuccess',
  },
  LoginFail: {
    value: 8,
    label: 'MTS_LoginFail',
    icon: 'fa-duotone fa-solid fa-wifi-exclamation',
    color: 'text-danger',
  },
  GetStreamSuccess: {
    value: 9,
    label: 'MTS_GetStreamSuccess',
  },
  GetStreamError: {
    value: 10,
    label: 'MTS_GetStreamError',
    icon: 'fa-duotone fa-solid fa-wifi-exclamation',
    color: 'text-danger',
  },
  GetStreaming: {
    value: 11,
    label: 'MTS_GetStreaming',
    icon: 'fa-duotone fa-solid fa-circle-nodes',
    color: 'text-danger',
  },
  CameraLostConnection: {
    value: 12,
    label: 'MTS_CameraLostConnection',
    icon: 'fa-duotone fa-solid fa-wifi-exclamation',
    color: 'text-danger',
  },
  Start: {
    value: 13,
    label: 'MTS_Start',
    icon: 'fa-duotone fa-solid fa-router',
    color: 'text-primary',
  },
  NotValidId: {
    value: 14,
    label: 'MTS_NotValidId',
    icon: 'fa-duotone fa-solid fa-do-not-enter',
    color: 'text-danger',
  },
  WrongParam: {
    value: 15,
    label: 'MTS_WrongParam',
    icon: 'fa-duotone fa-solid fa-do-not-enter',
    color: 'text-danger',
  },
  CameraNotUse: {
    value: 16,
    label: 'CameraNotUse',
    icon: 'fa-duotone fa-solid fa-do-not-enter',
    color: 'text-danger',
  },
  getLabelByValue(value: number): string | undefined {
    for (const key in MILESTONE_STATUS_CONSTANT) {
      if (MILESTONE_STATUS_CONSTANT[key].value === value) {
        return MILESTONE_STATUS_CONSTANT[key].label;
      }
    }
    return undefined;
  },
  getObjByValue(value: number): any {
    for (const key in MILESTONE_STATUS_CONSTANT) {
      if (MILESTONE_STATUS_CONSTANT[key].value === value) {
        return MILESTONE_STATUS_CONSTANT[key];
      }
    }
    return undefined;
  },
};
