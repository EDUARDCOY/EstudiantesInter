import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class LoadingService {
  private readonly pendingRequests = new Set<string>();
  private readonly isLoadingSubject = new BehaviorSubject<boolean>(false);

  readonly isLoading$: Observable<boolean> =
    this.isLoadingSubject.asObservable();

  start(id: string): void {
    this.pendingRequests.add(id);
    this.isLoadingSubject.next(true);
  }

  stop(id: string): void {
    this.pendingRequests.delete(id);
    this.isLoadingSubject.next(this.pendingRequests.size > 0);
  }
}
