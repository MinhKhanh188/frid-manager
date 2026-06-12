import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class UtilService {
  translateNotify(content) {
    const index = content.indexOf(']');
    const indexP = content.indexOf(',');
    if (index !== -1) {
      const [elFist, elSecond] = [content.slice(0, index + 1), content.slice(index + 1).trim()];
      return `${elFist} ${abp.localization.localize(elSecond, 'MEFOBASE')}`;
    } else if (indexP !== -1) {

      const [elFist, elSecond] = content.split(",");
      return `${abp.localization.localize(elFist, 'MEFOBASE')} ${elSecond}`;
    }
    return content;
  }
}
