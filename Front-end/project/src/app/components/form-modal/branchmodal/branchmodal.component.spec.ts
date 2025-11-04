import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BranchmodalComponent } from './branchmodal.component';

describe('BranchmodalComponent', () => {
  let component: BranchmodalComponent;
  let fixture: ComponentFixture<BranchmodalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BranchmodalComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BranchmodalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
