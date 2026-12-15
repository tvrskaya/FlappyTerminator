
Read the game vision and inspect the existing Unity project.

We are currently prototyping the flock mechanic. The goal is to validate whether controlling, expanding and losing individual members of a flying formation is enjoyable.

Now we have adding birds in flock, damaging flock birds, birds removes on death from flock, flock jumps as player jump

Work in already created FlockPrototype scene.

For now, focus exclusively on:
Check Enemies part of GameRules. For now I need enemies waves logic, which is creating same amount of enemies every fixed amount of time.
Make enemies fly from the right part of the screen to the left. They appeared behind the screensize and goes to behind of the left part.
Make them be created and released using object spawner.

Before implementation, identify unresolved behavioral decisions in these mechanics and discuss them with me.

Reuse existing systems wherever possible. Do not introduce bird abilities, progression, new combat mechanics or unrelated architectural changes.

Keep formation spacing and movement parameters configurable through the Inspector.

The goal is a minimal, playable experiment, not a production-ready flock framework.
