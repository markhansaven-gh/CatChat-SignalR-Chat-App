import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Inchat } from './inchat';

describe('Inchat', () => {
  let component: Inchat;
  let fixture: ComponentFixture<Inchat>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Inchat],
    }).compileComponents();

    fixture = TestBed.createComponent(Inchat);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
