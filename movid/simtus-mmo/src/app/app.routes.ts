import { Routes } from '@angular/router';
import { LoginComponent } from './pages/auth/login/login.component';
import { RegisterComponent } from './pages/auth/register/register.component';
import { InicioComponent } from './pages/game/inicio/inicio.component';
import { InventarioComponent } from './pages/game/inventario/inventario.component';
import { clasificatoriaComponent } from './pages/game/clasificatoria/clasificatoria.component';
import { PerfilComponent } from './pages/game/perfil/perfil.component';
import { BatallaComponent } from './pages/game/batalla/batalla.component';
import { authGuard } from './core/guards/auth.guard';
import { TiendaComponent } from './pages/game/tienda/tienda.component';

export const routes: Routes = [
    
    
    { path: 'login', component: LoginComponent, canActivate: [authGuard] },
    { path: 'register', component: RegisterComponent, canActivate: [authGuard] },
    { path: 'inicio', component: InicioComponent, canActivate: [authGuard] }, 
    { path: 'inventario', component: InventarioComponent, canActivate: [authGuard] }, 
    { path: 'clasificatoria', component: clasificatoriaComponent, canActivate: [authGuard] },
    { path: 'perfil', component: PerfilComponent, canActivate: [authGuard] },
    { path: 'batalla', component: BatallaComponent, canActivate: [authGuard] },
    { path: 'tienda', component: TiendaComponent, canActivate: [authGuard] },
    { path: '', redirectTo: 'login', pathMatch: 'full' },
    { path: '**', redirectTo: 'login' }

    
];
