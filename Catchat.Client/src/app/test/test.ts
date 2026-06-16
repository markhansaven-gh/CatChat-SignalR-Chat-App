import { Component, NgModule } from '@angular/core';
import { OnInit } from '@angular/core';
import { weapons, armors, characters, Weapon } from './test-data'
import { CommonModule } from '@angular/common'
import { range } from 'rxjs';
import { FormsModule } from '@angular/forms'

@Component({
  selector: 'app-test',
  imports: [CommonModule, FormsModule],
  templateUrl: './test.html',
  styleUrl: './test.css',
})
export class Test implements OnInit {

  public weaponsData: Weapon[] = [];

  public headerValue: string = "";

  constructor() {}

  ngOnInit() { 
  }

}
