
### Plain vision

A game about flock of birds. Flappy-bird-like movement. Player must gather different birds with abilities which can complement entire flock. Abilities
is different, so player must build desired flock so the abilities fit in together. Some birds can impower only birds which near them

An example which I imagine: player gather birds. One is a hawk who slams into enemies with damage impact, raven who gets smthing every time u sacrifice bird.
Some bird who intercepts damage from other birds or some bird who split received damage to others. Bird who make impact every time its receive damage.
Bird who replicate bird in front of it.
And so we can get:
one thread of flock:
(spawn replicated birds) -> Replicate bird -> Bird who make impact on damage received -> main bird  
second thread of flock:
bird who splits damage on all birds in flock -> main bird

### Flock
V-shape flock. There is lead-bird with some main ability and other which complement entire build.
