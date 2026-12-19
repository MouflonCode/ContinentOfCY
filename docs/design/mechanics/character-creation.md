# Character Creation

## Rules

- Players start with one customizable character.
- Customization: name, gender (male/female), skin, eye color, hair color.
- New characters start classless.
- Characters belong to the account. The same character can enter any Game Server.
- Character names are unique across the whole game.

## Slice status

Implemented as a create form after Game Server select. Gender stays Male/Female. Skin, eyes, and hair use named catalog swatches. A live 3D preview uses the same placeholder appearance renderer as the world and updates before Create Character is pressed. Selecting a roster character previews that saved look, then Enter World joins. Create still sends the same Gender, Skin, EyeColor, and HairColor bytes. Appearance, level, and last position persist on the account and are available after choosing any Game Server. Nearby players show those spawn bytes on the character visual. Hair style and extra create options can extend `CharacterAppearanceData` later without changing the renderer interface.
