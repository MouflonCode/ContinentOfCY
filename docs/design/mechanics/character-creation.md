# Character Creation

## Rules

- Players start with one customizable character.
- Customization: name, gender (male/female), skin, eye color, hair color, and hair style.
- Gender stays Male/Female.
- Skin uses the Fair, Light, Light Medium, Medium, Tan, Dark, and Deep depths from the skin chart. Each depth has 3 undertones: Fair and Light use Cool, Neutral, Warm; Light Medium and Medium use Warm, Neutral, Olive; Tan uses Warm, Golden, Olive; Dark uses Warm, Cool, Neutral; Deep uses Cool, Warm, Neutral.
- Eyes use Brown, Blue, Hazel, Amber, Green, Gray, Black, Albino, and Heterochromia. Heterochromia tints the left eye brown and the right eye blue.
- Hair color stays Black, Brown, Blonde, Red, and White.
- Hair style uses 3 placeholder wigs on the bald head: Crop, Long, and Tail. Later 3D hair meshes replace those wigs without changing the create bytes.
- New characters start classless.
- Characters belong to the account. The same character can enter any Game Server.
- One account has one live character on a Game Server. Entering with another character replaces the previous live session. Closing the client leaves the world.
- Character names are unique across the whole game.

## Slice status

Implemented as a create form after Game Server select. Gender stays Male/Female. Skin, eyes, and hair use named catalog swatches that wrap across rows. Hair style uses a Crop / Long / Tail toolbar. A live 3D preview uses the same placeholder appearance renderer as the world and updates before Create Character is pressed. Selecting a roster character previews that saved look, then Enter World joins. Create sends Gender, Skin, EyeColor, HairColor, and HairStyle bytes. Login clamps those bytes to the catalog limits. Appearance, level, and last position persist on the account and are available after choosing any Game Server. Nearby players show those spawn bytes on the character visual. The placeholder body stays bald and skin-tinted; hair is a separate wig. Eyes and pupils sit on the front of the capsule so iris color is visible. The create preview camera looks at the face. Helmet HideHair still hides the whole wig. Closing the Unity client drops the Game Server socket, and a later enter with another character on the same account replaces any leftover live session. Later skinned meshes and real hair models implement the same renderer interface.
