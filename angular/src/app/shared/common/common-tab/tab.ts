import { TemplateRef, Type } from "@angular/core";

export interface TabConfig {
    title: string;
    Description: string;
    hide?:()=> boolean;
  
    component: Type<any>; // Component con cần load
  
    buttons?: TabButton[];
  }
  
  export type ButtonType = 'button' | 'excel' | 'template';
  
  export interface TabButton {
    label?: string;
    icon?: string;
    type: ButtonType;
    class?: string;
    onClick?: (component) => void;
  }
  