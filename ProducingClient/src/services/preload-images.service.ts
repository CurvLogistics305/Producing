import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class PreloadImagesService {
  preload(images: string[]): void {
    images.forEach(image => {
      const img = new Image();
      img.src = image;
    });
  }
}
