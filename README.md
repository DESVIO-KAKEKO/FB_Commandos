<div align="center">



\# COMMANDOS



\*\*A top-down game made with Unity version 6000.6.5f1\*\*



\*\*Author:\*\* Felix Balasakis



</div>



\---



\##  Table of Contents



\- \[Controls \& Camera](#-controls--camera)

\- \[Vision, Raycast \& Gizmos](#️-vision-raycast--gizmos)

\- \[Navigation \& Patrol](#-navigation--patrol)

\- \[Interactions, Inventory \& Locks](#-interactions-inventory--locks)

\- \[Finite State Machine](#-finite-state-machine)

\- \[Game Loop](#-game-loop)

\- \[UI](#️-ui)

\- \[Tech Stack](#️-tech-stack)



\---



\## Controls \& Camera



Top-down movement, playable with keyboard or gamepad.



| Input | Action |

|:------|:-------|

| `Z` `Q` `S` `D` | Move (AZERTY layout) |

| `↑` `←` `↓` `→` | Move (arrow keys) |

| Left stick | Move (controller) |



\*\*Features\*\*



\-  Top-view movement

\-  The player \*\*cannot walk through walls\*\*

\-  The player \*\*cannot leave the playable zone\*\*

\-  The camera \*\*follows the player\*\*



\---



\##  Vision, Raycast \& Gizmos



How the guard sees the player:



| Step | Technique |

|:-----|:----------|

| \*\*Direction\*\* | Direction vector from the guard to the target |

|  \*\*Field of view\*\* | Angle check using `Vector3.Dot` |

|  \*\*Line of sight\*\* | `Physics.Raycast` with a \*\*layer mask\*\* to detect obstacles |

|  \*\*Debug\*\* | \*\*Gizmos\*\* visible in the Scene viewport |



>  A target is only detected if it is \*\*inside the view angle\*\* \*and\* there is \*\*no obstacle\*\* between the guard and the player.



\---



\##  Navigation \& Patrol



\-  \*\*Baked NavMesh\*\* covering the level

\-  \*\*NavMeshAgent\*\* used to move the guard

\-  The guard \*\*patrols between multiple waypoints\*\*



\---



\##  Interactions, Inventory \& Locks



\-  Custom \*\*`IInteractible`\*\* interface

\-  \*\*At least 2 different interactions\*\* implemented

\-  Interactions can be \*\*locked behind prerequisites\*\* (inventory / key system)



\---



\##  Finite State Machine



The guard is driven by a \*\*4-state machine\*\*:



| State | Behaviour |

|:------|:----------|

|  \*\*Patrol\*\* | Walks between waypoints |

|  \*\*Alert\*\* | Has noticed the player |

|  \*\*Observe\*\* | Searches around after losing the target |

|  \*\*Shooting\*\* | Attacks the player |



\-  State changes depend on \*\*player detection\*\* and on whether the guard \*\*forgets the target\*\*

\-  \*\*Visual feedback\*\* through the \*\*light color\*\* of the guard



\---



\##  Game Loop







Player touched by a guard  \*\*Defeat\*\*

Extraction point reached  \*\*Victory\*\*





\---



\##  UI



\-  Menus

\-  \*\*Defeat\*\* and \*\*Victory\*\* screens

\-  \*\*Replay\*\* button



\---





