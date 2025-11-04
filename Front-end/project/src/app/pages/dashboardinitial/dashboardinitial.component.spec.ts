import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DashboardinitialComponent } from './dashboardinitial.component';

describe('DashboardinitialComponent', () => {
  let component: DashboardinitialComponent;
  let fixture: ComponentFixture<DashboardinitialComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardinitialComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DashboardinitialComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
