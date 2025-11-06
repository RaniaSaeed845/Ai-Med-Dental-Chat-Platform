import { ComponentFixture, TestBed } from '@angular/core/testing';

import { XrayResult } from './xray-result';

describe('XrayResult', () => {
  let component: XrayResult;
  let fixture: ComponentFixture<XrayResult>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [XrayResult]
    })
    .compileComponents();

    fixture = TestBed.createComponent(XrayResult);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
