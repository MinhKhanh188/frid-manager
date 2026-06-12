import { Component, ComponentRef, Injector, Input, OnChanges, OnDestroy, SimpleChanges, ViewContainerRef } from '@angular/core';

@Component({
  selector: 'dvs-proxy',
  template: '',
})
export class DvsProxyComponent implements OnChanges, OnDestroy {
  @Input() component: any;
  @Input() inputs: any;

  private ref?: ComponentRef<any>;

  constructor(private vcr: ViewContainerRef, private injector: Injector) {}

  ngOnChanges(changes: SimpleChanges): void {
    // re-create on any change to keep things simple
    this.vcr.clear();
    this.ref?.destroy();
    this.ref = undefined;

    if (this.component) {
      this.ref = this.vcr.createComponent(this.component, { injector: this.injector });
      if (this.inputs && this.ref.instance) {
        Object.assign(this.ref.instance, this.inputs);
      }
    }
  }

  ngOnDestroy(): void {
    this.vcr.clear();
    this.ref?.destroy();
  }
}
