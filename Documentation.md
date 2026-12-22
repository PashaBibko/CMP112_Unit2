### How To Play

Press the SPACE key to choose the location for the block and try to make the tallest tower possible.
[Link to GitHub](https://github.com/PashaBibko/CMP112_Unit2)

### AI Statement
No AI was used for this project.

### Criteria met

#### User input through keyboard or controller

Keyboard input is used to trigger when the block should fall in `Block.cs`:
```csharp
if (Input.GetKeyDown(KeyCode.Space)) 
{
    StoppedPosition = transform.position;
    Body.useGravity = true;
}
```

#### One object the player has control over

The player has control over where each of the blocks falls by clicking space when they think is the best 
timing.

#### At least two objects that interact with each other

All blocks in the tower can interact with each other and can cause the entire tower to topple over if not 
placed correctly.

#### One object that is primarily controlled by the physics system

All of the blocks that make up the tower in game are controlled by the physics system once the player 
chooses where they should drop.

#### Music + Sound Effects

Background music is playing at all times during the game and `SfxManager` is used to play sounds when the 
blocks land on the base of the tower.

#### Use of the inspector to expose variables

`BlockSpawner` exposes multiple variables to the inspector to both reference components in other game 
objects and controlling the behavior of how the blocks spawn:
```csharp
[SerializeField] private Material[] BlockMaterials;
[SerializeField] public GameObject BlockPrefab;
[SerializeField] public float InitialHeight;
[SerializeField] public Text ScoreText;
[SerializeField] public float SpawnDistance;
```

#### A random element (use of Mathf.Random or equivalent)

`Random.Range` is used in `BlockSpawner.cs` to get a random color for the blocks using rejection sampling:
```csharp
int matIndex;
do {
    matIndex = Random.Range(0, BlockMaterials.Length);
} while (matIndex == mPreviousMaterialIndex);
mr.sharedMaterial = BlockMaterials[matIndex];
```

### Three Most Interesting Parts

#### Keeping track of the highest block

One of the most important parts of programming the game was creating a system to track how high up the
current tallest block is. This is because it is needed to both position the camera correctly and determine
where the next block should spawn. Without positioning the camera correctly the tower may be off-screen
which would make it almost impossible for the player to line up the blocks correctly. Whereas if the
blocks do not spawn at the correct height it could either spawn too high meaning the player would find it
too hard to judge when to make the blocks fall. Alternatively they could spawn too low and crash into the 
tower.

One of the simplest approaches would be to store a list of all of the currently spawned in blocks, and
every frame iterate over each of them to find which one is positioned highest.
```csharp
float mCurrentHightestBlockHeight
List<Block> mSpawnedBlocks;

// Creating the blocks
GameObject go = Instantiate(BlockPrefab, transform);
Block block = go.GetComponent<Block>();
mSpawnedBlocks.Add(block);

// In Update()
mCurrentHightestBlockHeight = 0f;
foreach (Block block in mTowerBlocks)
    mCurrentHightestBlockHeight = Mathf.Max
    (
        CurrentHightestBlockHeight,
        block.transform.position.y
    );
```

However, this approach has one major flaw, which is that when a block spawns in it will be counted as the
tallest, even though it does not represent the height of the tower in any way. Because of this it means
that the camera will go down with every block as it falls which can be quite jarring for the player. It
also means that when a new block spawns in it thinks the tower is as tall as where the previous one
spawned. Because of this it will have to spawn unnecessarily high in order not to "collide" with where it
thinks the tower is.

The way I chose to solve this issue was to only add the Block instances to the list when they became part
of the tower. I do this by checking when a block collides with another collider whether that collider is
a Block component and is already part of the tower. And if it is it adds the instance to the list.
```csharp
// In Block.OnCollisionEnter
if (coll.gameObject.TryGetComponent(out Block other))
{
    if (other.mIsPartOfTower)
        AddToTower();
}
```

However, with only the above code added no block can ever get added to the tower as it requires another
block to already been added creating a circular dependency. In order to fix this we add another case to
add a block to the tower, which is when it collides with the base provided to create the tower on.
```csharp
// Continued on from previous snippet
else if (coll.gameObject.name == "TowerBase")
    AddToTower();
```

#### Screen-wide edge detection effect

The main part of the art style in the game is the outlined edges on all objects, which I implemented to
make the game stand out more when compared to basic Unity projects. One way I could've implemented it was
by having each object use a custom material that drew the outline to the screen. However, I wanted to go
for a slightly different look, so I instead used a full screen renderer pass as a renderer feature.

It works by treating the rendered scene as a 2D image and allows a shader to read from it and output a new
texture. Now there are lots of way to detect edges when working with textures often using the depth buffer
or the surface normals of the rendered objects. However, these are often quite complex to implement, so I
decided to stick to a relatively simple approach of detecting edges as a large change in color. This
approach mainly works in my game because all of the objects are made of block colors so it does not
misidentify textures with multiple colors as edges.

How it works in the shader is it gets the color of the texture at its current position, which it then
compares with each of the surrounding pixels and adds up the difference.
```hlsl
half4 original = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
for (int y = -1; y <= 1; y++)
{
    for (int x = -1; x <= 1; x++)
    {
        half4 sample = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(x, y));
        difference += abs(original.r - sample.r);
        difference += abs(original.g - sample.g);
        difference += abs(original.b - sample.b);
    }
}
difference /= 9;
```

If the difference is above a certain threshold (I found 0.02 to be a good threshold for this project) it
paints the pixel black instead of the original color of the pixel. With this process I only ran into one
small issue with incorrect edge detection which was with the different colors in the skybox. To fix it I
replaced the skybox with a solid color for the background which also helped to fit the general art style
of the game.

#### Playing a sound when a block lands

To add a bit of feedback when a block lands on the tower I wanted to add a little sound effect when a
block lands on the tower. This is quite simple to do as you can simply make it play a sound inside the
`OnCollisionEnter` function of the block class. However, this gives no feedback to the player of how the
block has landed and hearing the same sound effect over and over again can get quite repetitive and
annoying.

To fix the first issue, we can get the angular velocity of the block when it lands. This is because a
block that lands smoothly will not have to rotate to match the surface it lands on, so we should just be
able to compare the angular velocity with `Vector3.zero` to see if it lands smoothly. We then use that to
tell the `SfxManager` to either play a heavy or light impact sound.
```csharp
Vector3 av = Body.angularVelocity;
bool cleanLanding = av == Vector3.zero;
SfxManager.Play(cleanLanding ? Sfx.ImpactLight : Sfx.ImpactHeavy);
```

However, as the tower naturally sways the blocks need to have some rotational force applied to them so
that they line up properly. Because of this we adjust the approach to comparing each of the 3 axes of the
vector to see if they are greater than 1.5. I chose this value as from my testing it was around 1.2 to
1.4 that was the highest value when blocks would land on flat(ish) towers.
```csharp
bool cleanLanding = Mathf.Abs(av.x) < 1.5f && Mathf.Abs(av.y) < 1.5f && Mathf.Abs(av.z) < 1.5f;
```

The other issue that I had with the sound effects was hearing the same effect over and over again. The way
I fixed this was by for each sound instead of having one possible sound I instead had multiple (5). Then
when `SfxManager.Play` was called one of the sounds was randomly selected to play.
```csharp
int index = Random.Range(0, Sounds.Length)];
AudioClip clip = Sounds[index];
mAudioSource.PlayOneShot(clip);
```

### Evaluation

The main success of this project was that I was able to fully complete this small game. Everything that I
had originally planned to be implemented into the game was accomplished and because of this the final
product is a relatively polished experience.

However, there are definitely a couple of areas that I could have expanded further and improved. One of 
these being that the overall game experience is over quite fast as there is nothing to unlock. I could
have done this whilst still keeping the overall game loop simple in a variety of ways such as having 
cosmetic rewards for reaching certain score milestones. There are also ways I could have improved the 
game loop with more variation whilst still keeping the overall feel of the game such as by introducing 
different shapes for the player to make their tower out of. An alternative could also be having the 
blocks of the tower be made of different materials that have various interactions with each other.
Another improvement I could have made to the game would be to add a score tracking system to the game,
this could provide a visual indicator as to when they have achieved a new high score. The final major
improvement I think I could make to the game would be some menus for accessibility. This is because
currently there is no way to change the volume of the music/sound effects, change the key used to drop
the blocks or properly exit the game.

I also feel that my performance whilst working on this project could have been improved. The main area
which I feel that I could hae done better was starting to work on the project earlier and not leaving
it to the last minute. Because of this the project does not fully represent my skill and also did not
end up pushing my skills too much as I spent most of the time trying to meet the criteria and make a
finished game. It also meant that I was not able to experiment with more intricate features or make a
more interesting game.

Despite the limited time I had left myself to work on this project, I was able to experiment with some
new features in Unity, the main one being the custom renderer features. This allows custom shaders to be
run on the screen's texture before it is displayed which in this project I used to color the edges of
shapes black. I hope to use it in projects in the future as it is a very useful feature and can be used
for a lot more advanced effects and techniques than what I was able to achieve.

### External Assets Used

- Impact Sounds from [kenny.nl](https://kenney.nl/assets/impact-sounds)
- Dobranoc background music by OceanKing from [pixabay.com](https://pixabay.com/music/modern-classical-dobranoc-219730/)
