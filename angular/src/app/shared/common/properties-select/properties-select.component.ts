import { AppComponentBase } from '@shared/common/app-component-base';
import { Component, Injector, Input, OnInit } from '@angular/core';
import { TreeNode } from 'primeng/api';
import data from '@shared/constants/master-data.json';

@Component({
  selector: 'properties-select',
  templateUrl: './properties-select.component.html',
  styleUrls: ['./properties-select.component.scss'],
})
export class PropertiesSelectComponent extends AppComponentBase implements OnInit {
  @Input() selectedNodes: TreeNode[] = [];
  @Input() scrollHeight: number = 300;
  @Input() value: any;
  datas: TreeNode[] = [];

  constructor(injector: Injector) {
    super(injector);
  }

  ngOnInit(): void {
    this.datas = data;
  }

  // Kiểm tra node có phải màu hay không
  isColorNode(node: any): boolean {
    if (node.type === 'Color') return true;

    const colors = [
      'red', 'blue', 'green', 'yellow', 'black', 'white',
      'pink', 'grey', 'gray', 'purple', 'brown', 'orange', 'pattern'
    ];
    return colors.includes(node.label?.toLowerCase());
  }

  // Toggle chọn
  toggleSelection(node: TreeNode) {
    const idx = this.selectedNodes.findIndex((n) => n.key === node.key);
    if (idx > -1) {
      this.selectedNodes.splice(idx, 1);
    } else {
      this.selectedNodes.push(node);
    }
    this.selectedNodes = [...this.selectedNodes];
  }

  isSelected(node: TreeNode): boolean {
    return this.selectedNodes.some((n) => n.key === node.key);
  }
}
