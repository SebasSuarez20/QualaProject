import { Routes } from '@angular/router';
import { AuthGuard } from './guards/auth.guard';
import { AuthLoginGuard } from './guards/authLogin.guard';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { DashboardComponent } from './components/sidebar/sidebar.component';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: 'login',
    canActivate:[AuthLoginGuard],
    loadChildren:()=> import('./Shared/login/login.module').then(m => m.LoginModule)
  },
  {
    path: 'index',
    component:DashboardComponent,
    canActivate:[AuthGuard],    
    children:[
        {
          path:'dashboard',
           loadChildren:()=> import('./Shared/dashboard/dashboard.module').then(m => m.DashboardModule),
          runGuardsAndResolvers:'paramsOrQueryParamsChange'
        },
        {
          path:'branch',
           loadChildren: () => import('./Shared/branch/branch.module').then(m => m.BranchModule),
           runGuardsAndResolvers:'paramsOrQueryParamsChange'
        },
        {
          path:'user',
         loadChildren: () => import('./Shared/user/user.module').then(m => m.UserModule),
         runGuardsAndResolvers:'paramsOrQueryParamsChange'
        }
    ]
  },
  {
    path:"**",
    component:NotFoundComponent
  }
];