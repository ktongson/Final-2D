# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One problem that was really frustrating was fixing the player's jumping mechanic. At first when starting the game, the cat just floated and its y position just kept decreasing. I thought it was just an error in my jumping code within the Player class. So I double-checked my Update() method to make sure pressing W or the UP key would only allow the player to jump when _isGrounded was tru. The OnCollisionStay2D() correctly detected when the player was touching an obkect with the Ground tag, and same with OnCollisionExit2D(), where it detected when the player left the ground instead. However, the problem still persisted, so I checked the Tilemap properties in the inxpector and I forgot to add the Tilemap Collider 2D and the Composite Collider 2D components, or I may have deleted it by accident. Even though that was solved, when I tested again another problem popped up where the platforms started to move and float whenever I collided with them. But, this was a simpiler fix by just changing their Rigidbodt2D types from Dynamic to Static, while I kept the player's Rigidbody2D Dynamic. I also checked the Freeze Rotation Z on the player to prevent the cat from spinning from any collisions. 
Testing the game again, and the cat was able to properly jump correctly and with no crazy, spinny, floating platforms or ground. This showed me that not all issues come from the coding, sometimes it could just be a simple Inspector mistake where I forget to add components. 
### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)