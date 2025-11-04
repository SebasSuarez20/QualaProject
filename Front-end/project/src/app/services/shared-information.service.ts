import { Injectable, signal } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SharedInformationService<T> {

  private information = signal<T | null>(null);
  private data = new BehaviorSubject<T | null>(null);
  private listeningData = new BehaviorSubject<T | null>(null);

  constructor() {}

  public getInformation() {
    return this.information();
  }

  public setInformation(data: T) {
    this.information.set(data);
  }

  public getDataObservable() {
    return this.data;
  }

  public setDataObservable(data: T | null) {
    return this.data.next(data);
  }

  public getListeningDataObservable() {
    return this.listeningData;
  }

  public setListeningDataObservable(data: T | null) {
    this.listeningData.next(data);
  }

}
