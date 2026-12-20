# Character Creation

## Rules

- Players start with one customizable character.
- Customization: name, gender (male/female), skin, eye color, hair color, and hair style.
- Gender stays Male/Female.
- Skin uses the Fair, Light, Light Medium, Medium, Tan, Dark, and Deep depths from the skin chart. Each depth has 3 undertones: Fair and Light use Cool, Neutral, Warm; Light Medium and Medium use Warm, Neutral, Olive; Tan uses Warm, Golden, Olive; Dark uses Warm, Cool, Neutral; Deep uses Cool, Warm, Neutral.
- Eyes use Brown, Blue, Hazel, Amber, Green, Gray, Black, Albino, and Heterochromia. Heterochromia tints the left eye brown and the right eye blue.
- Hair color stays Black, Brown, Blonde, Red, and White.
- Hair style uses the Universal Base Characters pack meshes: Buzz, Part, Long, Buns, and Beard. Buzz picks the male or female buzzed mesh. Buns is female only. Beard is male only and is facial hair on a bald scalp. Switching gender drops a style the new gender cannot wear back to Buzz.
- New characters start classless.
- Characters belong to the account. The same character can enter any Game Server.
- One account has one live character on a Game Server. Entering with another character replaces the previous live session. Closing the client leaves the world.
- Character names are unique across the whole game.

## Slice status

Implemented as a create form after Game Server select. Gender stays Male/Female. Skin, eyes, and hair use named catalog swatches that wrap across rows. Hair style uses a toolbar of the styles that gender can wear: male shows Buzz / Part / Long / Beard, and female shows Buzz / Part / Long / Buns. A live 3D preview uses the same modular appearance renderer as the world and updates before Create Character is pressed. Selecting a roster character previews that saved look, then Enter World joins. Create sends Gender, Skin, EyeColor, HairColor, and HairStyle bytes. Login clamps those bytes to the catalog limits. Appearance, level, and last position persist on the account and are available after choosing any Game Server. Nearby players show those spawn bytes on the character visual. The Quaternius Universal Base Characters male and female bodies supply the skinned mesh, eyes, and eyebrows. Hair meshes rebind to the body bones. Skin remaps the pack Light or Dark maps toward the selected depth and undertone swatch, baked onto skin pixels only so the gray underwear stays the same when depth or undertone changes. The create preview lights follow the camera, so the chosen skin stays readable from the front, side, and back. Hair and eyebrows take the selected hair color. Eye color paints only the iris pixels on the shared eye map, so the sclera, pupil, and highlight stay unchanged. Heterochromia currently uses the left iris color on both eyes. The create preview renders a sharp 888x1368 upper-body view with 4x MSAA, and the body, hair, and eye maps stay uncompressed. The preview character plays the Quaternius Universal Animation Library Idle_Loop clip on both the male and female bodies. The default shot frames the head and chest, and that shot is also the farthest zoom. Drag left or right on the preview to rotate, drag up or down to pan within the upper body, and scroll to zoom in on the face. Helmet HideHair still hides the hair mesh. If the modular catalog is missing, the client falls back to the placeholder capsule. Closing the Unity client drops the Game Server socket, and a later enter with another character on the same account replaces any leftover live session.
