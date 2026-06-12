export enum StatusActive {
    ACTIVE = "ACTIVE",
    IN_ACTIVE = "IN_ACTIVE",
  }
  
  
  export const StatusOptions = (l: (key: string) => string) => [
    { label: l("statusDisplayActive"), value: StatusActive.ACTIVE },
    { label: l("statusDisplayInActive"), value: StatusActive.IN_ACTIVE },
    
  ];
  
  export enum SeverityLevel {
    LessSerious = 1,
    Serious = 2,
    VerySerious = 3,
}

  export const AlertManagementSeverityLevelConst = {
    LessSerious: {
        label: 'LessSerious',
        value: SeverityLevel.LessSerious,
        colorClass: 'badge-light-info',
    },
    Serious: {
        label: 'Serious',
        value: SeverityLevel.Serious,
        colorClass: 'badge-light-warning',
    },
    VerySerious: {
        label: 'VerySerious',
        value: SeverityLevel.VerySerious,
        colorClass: 'badge-light-danger',
    },
};

export enum AlertStatusEnum {
    NEW = 1,
    PROCESS = 2,
    PAUSE = 3,
    DONE = 4,
}

export const AlertStatusOptions = (l: (key: string) => string) => [
    { label: l("AlertManagementNew"), value: AlertStatusEnum.NEW },
    { label: l("AlertManagementProcess"), value: AlertStatusEnum.PROCESS },
    { label: l("AlertManagementPause"), value: AlertStatusEnum.PAUSE },
    { label: l("AlertManagementDone"), value: AlertStatusEnum.DONE },
];

export const STATUS_ALERT_MANAGEMENT_CONSTANT = {
    NEW: {
        label: 'AlertManagementNew',
        value: 1,
        color: '#FFB800',
        colorClass: 'text-bg-warning',
    },
    PROCESS: {
        label: 'AlertManagementProcess',
        value: 2,
        color: '#9A9CAE',
        colorClass: 'text-bg-success',
    },
    PAUSE: {
        label: 'AlertManagementPause',
        value: 3,
        color: '#DE2227',
        colorClass: 'badge-light-danger',
    },
    DONE: {
        label: 'AlertManagementDone',
        value: 4,
        color: '#9A9CAE',
        colorClass: 'text-bg-success',
    },
};
