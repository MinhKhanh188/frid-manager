export default class Template {
    template: HTMLTemplateElement;
    constructor(name) {
        this.template = document.createElement('template');
        this.template.innerHTML = `
              <style>
                  .camera {
                      width: 100%;
                      height: 100%;
                  }
                  .player {
                      width: 100%;
                      height: 100%;
                      display: block;
                  }
              </style>
              <div class="shadowWrapper">
                  <div class="camera">
                      <video class="player" part="video-player" id="video-milestone"></video>
                  </div>
              </div>
          `;
    }

    get() {
        return this.template;
    }
}
