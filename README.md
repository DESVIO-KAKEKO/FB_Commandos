Felix Balasakis - COMMANDOS



Made using unity version 6000.6.5f1



Project content : 



\-Controls and camera

Top view mouvement, with ZQSD, ARROWS or CONTROLLER

Player doesnt walk through Walls and cant leave playable zone

Camera follow player



\-Vision, raycast and gizmos

Direction vector

Angle field with Vector3.Dot

Physics.Raycast used with mask to detect obstacles

Gizmos visible in viewport



\-Navigation, patrol

Baked Navmesh

Navmesh agent used to move Guard

Guard patrol between multiple points



\-Interractions, invetory/lock

Define IInteractible interface

Give at least 2 different interactions

Iteraction locked by other prerequisites



\-Finished State Machine

Four state for Guard, patrol, alert, observe and shooting

State change with player detection and if Guard forget the target

Visuals feedback with light color



\-Gameloop

Defeat when player is touched by a guard

Victory when extraction point reached

Defeat and Victory screen

replay button



\-UI

Menus





