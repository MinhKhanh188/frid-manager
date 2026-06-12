export enum GenderEnum {
    MALE = "MALE",
    FEMALE = "FEMALE",
    OTHER = "OTHER",
  }
  
  export const GenderOptions = (l: (key: string) => string) => [
    { label: l("Male"), value: GenderEnum.MALE },
    { label: l("Female"), value: GenderEnum.FEMALE },
    { label: l("Others"), value: GenderEnum.OTHER },
  ];

  