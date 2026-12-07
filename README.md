# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One problem that was really frustrating was fixing the player's jumping mechanic. At first when starting the game, the cat just floated and its y position just kept decreasing. I thought it was just an error in my jumping code within the Player class. So I double-checked my Update() method to make sure pressing W or the UP key would only allow the player to jump when _isGrounded was tru. The OnCollisionStay2D() correctly detected when the player was touching an obkect with the Ground tag, and same with OnCollisionExit2D(), where it detected when the player left the ground instead. However, the problem still persisted, so I checked the Tilemap properties in the inxpector and I forgot to add the Tilemap Collider 2D and the Composite Collider 2D components, or I may have deleted it by accident. Even though that was solved, when I tested again another problem popped up where the platforms started to move and float whenever I collided with them. But, this was a simpiler fix by just changing their Rigidbodt2D types from Dynamic to Static, while I kept the player's Rigidbody2D Dynamic. I also checked the Freeze Rotation Z on the player to prevent the cat from spinning from any collisions. 
Testing the game again, and the cat was able to properly jump correctly and with no crazy, spinny, floating platforms or ground. This showed me that not all issues come from the coding, sometimes it could just be a simple Inspector mistake where I forget to add components. 
### Milestone 2
When building the scoring system I had trouble with the rarity portion of each item. In the last milestone, my game only needed to keep track of whether an item on the checklist was kicked or not. So, now I created the enum Rarity as requested. However, when adding the rarity parameter to Kicked() in the GameController class, I got an error. So it didn't even let me enter in Play Mode to test if the scoring system even worked. The error was traced backed to the Kickable class, and it turns out I just forgot to update the method call, which was still only passing in the GameObject. Without that second argument, the GameController doesn't know the rarity of the item being kicked. So I just passed both gameObject and _rarity into _gameController.Kicked(). Then implemented a switch statement to increase the counter depending on the item's rarity. 
There was also anothe issue where I forgot to implement a way for the game to end when all the required items on the checklist were kicked. The game kept going until the timer ran out, so I had to wait 60 seconds to see if the game worked, even if the player had already completed the objective. Since I already had a list in GameController class, I though I could just reuse it instead of cerating another variable to keep track of the remaining items. Inside Kicked() I used _requiredItems.Remove(item) to get rid of the item from the list after updating the checklist and points. I aded an if statement that checks whether _requiredItems.Count equals 0. If it does, EndGame() occurs, which essentially means it ends the game and displays the GameOver UI. So now I know how important the order of operation is when multiple game mechanics depend on each other, doing things out of order or saving it for later makes it harder to keep track of and is a hassle to try and find again later on. 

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