
# Goals:
### Objective Statement
In our prototype we aim to answer: “Can we give an arcade pinball player more agency over the ball while keeping the excitement high, and retain adequate difficulty?”

### Relevancy and Rationale
Our mechanic will allow the player more control over their loss so that they are not sitting and watching as the ball drops the entire time, and by doing so we plan to make the game of pinball more fun. Also, the introduction of a versatile mechanic for the player will introduce a new aspect of skill through this newly utilized control that was not previously needed in pinball. We are opting to exchange the burning wait time and heavy weight associated with loss for a more skillful and hopefully engaging adaptation of the genre.

# Mechanic:
### Pinball motion adjustment
The player should be able to dash through the combined use of a specific key and identified keys for direction to adjust their momentum. After performing this move, the ability will be revoked for a cooldown of roughly 2-3 seconds. Adjusting in an opposite direction than the one currently moving should be a harder task so as to not outweigh the impact of the flippers. The direction of the dash will also have a slight direction upward as well.

# Mechanic Challenge:
### Points Scoring / Holes
The challenge for the player and this mechanic will be to collect as many points as possible on the board, while sparing their boost adjustment to avoid holes littered around the board. If the player falls through, they will lose.

### Player Experience
The player should find that they have a versatile tool at their disposal that still requires a bit of skill to master. They could preserve it for escaping a direction towards the holes, opting to use it in a direction where they will score more points, or even as a last ditch effort in escaping upward out of a hole if timed right.

# Metrics Research
### Board Physics
To create accurate physics between each material on the board, online sources provide real life tests of kinetic/static friction as well as coefficients of restitution. This helps us determine how to accurately recreate a physics material’s frictions and bounciness. 

https://www.engineersedge.com/coeffients_of_friction.htm
https://docs.unity.com/en-us/engine/7000.0/manual/physics-section/physics-overview/collision-section/collider-surfaces/class-physics-material
https://www.samaterials.com/content/coefficient-of-restitution.html
https://www.engineeringtoolbox.com/friction-coefficients-d_778.html#gsc.tab=0

Furthermore, creating the flipper joints requires the usage of Unity’s hinge joints:
https://docs.unity.com/en-us/engine/6000.6/manual/physics-section/physics-overview/joints-section/class-hinge-joint

Lastly, any mathematics, angles weights, scale,, and general knowledge can be found here:
https://physicsofpinball.com/#chapters
https://pinside.com/pinball/forum/topic/whats-your-angle-on-pinball

Example of an arcade pinball machine:
https://youtu.be/aCOhLd9uXBs

Example of scoring system:
![Pinball Machine Reference Image](./DocumentationMedia/PinballRef.png)

# Iterations:
![Iteration 2 Image](./DocumentationMedia/iteration2.png)

Flippers Iteration #2: Flippers now Quaterionion.RotateTowards() a certain calculated angle
Issues:
If too fast, ball can pass through the flipper on hit
Doesn’t use torque, which is likely more realistic

![Iteration 3 Image](./DocumentationMedia/iteration3.png)

Flippers Iteration #3:
Using a hinge joint with both spring and motor enabled, the flippers can apply realistic physics around the anchor of the joint and reset naturally as well

# Extra Citations:
### Surface Materials:
https://www.poliigon.com
https://www.poliigon.com/texture/slip-match-oak-wood-veneer-texture/7760
https://www.poliigon.com/texture/brushed-steel-metal-texture/13386
https://www.poliigon.com/texture/smooth-rubber-handle-black/1082

No AI used in this project
