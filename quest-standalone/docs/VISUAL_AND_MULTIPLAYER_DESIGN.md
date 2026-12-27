# Kindle Fall: visual direction and online co-op specification

## Creative direction
Build an original cinematic space-opera universe with the visual language of large-scale science-fiction films: monumental silhouettes, lived-in spacecraft interiors, weathered futuristic architecture, luminous alien skies, dramatic planetary horizons, distinctive droid designs, rich environmental storytelling, and readable holographic navigation. Use original names, characters, designs, models, textures, and audio. Do not use ripped film/game assets or imply official Star Wars affiliation.

## Visual targets
- Quest 2 is the baseline: stable frame pacing, mobile-friendly materials, baked lighting where possible, low draw calls, occlusion, LODs, impostors, texture atlases, and streamed regions.
- Quest 3 / 3S / Pro can receive higher-resolution textures, denser foliage/props, improved shadows, reflections, and optional effects.
- Art direction: cohesive physically based materials, restrained emissive accents, atmospheric fog, layered sky and clouds, large recognizable landmarks, believable scale, purposeful color scripts, and detailed interiors.
- Day/night cycle: directional sun and moon lighting, sky color transitions, stars at night, local lights, and weather that changes visibility and ambience.
- Create a consistent asset pipeline with modular environment kits, original creature silhouettes, modular droids, original spacecraft, and reusable interior kits.

## Online co-op design
Online is optional; all core exploration and building must still run offline.
- Main menu: Solo / Online Friends / Settings.
- Host private room, generate short join code, join by code, leave room.
- Room browser is optional; private code is primary.
- Player presence: avatar, display name, emotes, voice-chat readiness indicator, connection status.
- Shared state: player transforms, emotes, current region, party membership, and agreed co-op puzzle state.
- Host-authoritative validation for room membership and shared progression; never trust client-supplied inventory or save state.
- Reconnect gracefully; show clear host migration or room-closed messages.
- Support small friend groups first; define and test a target cap before expanding.
- Keep personal homes and saves private by default. Home visits require owner consent.
- Avoid requiring a dedicated server for solo play. Online session service is only initialized after choosing Online.

## Networking architecture proposal
Keep the game client independent from a specific backend through an INetworkSession interface. Implement:
- OfflineSession: local single-player implementation, always available.
- OnlineSession: transport adapter for authenticated room sessions.
- RoomService: create/join/leave private rooms and resolve room codes.
- Replication: low-frequency avatar state, event-based interactions, interest management by region.
- SaveService: local profile as source of truth for solo progression; explicit validated opt-in sharing for co-op discoveries.
- Voice: use platform-approved voice services only after platform/API and privacy review.

Do not hardcode a provider until platform support, Quest compatibility, account requirements, cost, privacy, and long-term maintenance are checked. No online service can be truthfully called implemented until two real devices connect and exchange state.

## Initial multiplayer acceptance tests
1. Two Quest headsets on different networks can create and join a private room.
2. Both see each other's avatars with smooth, bounded latency.
3. Both can explore the same test region and see shared non-combat world interactions.
4. One player disconnects and reconnects without corrupting local saves.
5. A private home remains private unless its owner invites the group.
6. Solo mode launches with Wi-Fi disabled and has no online dependency.

## Milestones
A. Establish art bible, modular world scale, material budgets, lighting budgets, and Quest 2 profiling scene.
B. Create one polished Stratos outpost slice with a hangar, residential area, landing zone, alien landscape, day/night, weather, and a friendly NPC/droid.
C. Establish offline save and region streaming.
D. Build two-device online room proof of concept.
E. Add shared exploration, social interactions, and friend visits.
F. Expand planets, spacecraft, home customization, NPC routines, and content.

## Status discipline
This document is a design/engineering specification. It is not evidence that multiplayer, voice chat, a complete art pipeline, or a finished APK exists.