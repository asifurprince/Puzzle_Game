using UnityEngine;
using static MazeArt;

internal sealed class MazeSetPieces
{
    private readonly MazeArt art;
    private bool Orbital => art.orbital;
    public MazeSetPieces(MazeArt art) => this.art = art;

    public void Wall(Transform parent, Vector3 at, bool alongX)
    {
        var t = Node(Orbital ? "Bulkhead" : "Adobe rampart", parent, at);
        t.localRotation = Quaternion.Euler(0, alongX ? 0 : 90, 0);
        Box(t, "Main wall", V(0, .38f, 0), V(2.72f, .81f, .32f), art.WallFace, collision: true);
        Box(t, "Footing", V(0, .08f, 0), V(2.72f, .18f, .45f), art.Shadow);
        Box(t, "Coping", V(0, .80f, 0), V(2.71f, .12f, .48f), art.Trim);
        if (Orbital)
        {
            for (int i = -2; i <= 2; i++)
                Box(t, "Hull seam", V(i * .51f, .866f, 0), V(.40f, .015f, .086f), i == 0 ? art.Accent : art.Shadow);
        }
        else
        {
            for (int i = -2; i <= 2; i++)
                Box(t, "Merlon", V(i * .49f, .902f, 0), V(.25f, .16f, .39f), i % 2 == 0 ? art.Trim : art.WallFace);
        }
    }

    public void Pier(Transform parent, Vector3 at, bool boundary)
    {
        var t = Node(Orbital ? "Junction" : "Buttress", parent, at);
        float height = boundary && !Orbital ? 1.45f : .96f;
        art.Shape(t, "Pier body", 1, V(0, height * .5f, 0), V(.77f, height, .77f), art.Shadow);
        art.Shape(t, "Pier cap", 1, V(0, height, 0), V(.80f, .18f, .80f), art.Trim);
        if (Orbital)
            art.Shape(t, "Junction diode", 0, V(0, height + .102f, 0), V(.28f, .04f, .28f), art.Bright);
        else if (boundary)
            art.Shape(t, "Glazed finial", 2, V(0, height + .22f, 0), V(.49f, .38f, .49f), art.WallFace);
    }

    public void Tile(Transform parent, Vector3 at, int x, int z, int level)
    {
        var t = Node("Floor panel", parent, at);
        Box(t, "Paving", V(0, -.065f, 0), V(2.66f, .13f, 2.66f), art.Ground);
        if (Orbital)
        {
            float side = (x + z) % 2 == 0 ? -1 : 1;
            Box(t, "Service seam", V(.98f * side, .008f, 0), V(.018f, .012f, 2.48f), art.Detail);
            if ((x + z + level) % 3 == 0)
            {
                for (int i = -1; i <= 1; i++)
                    Box(t, "Inspection light", V(.98f * side, .016f, i * .21f), V(.054f, .015f, .10f), art.Trim, 45);
            }
        }
        else
        {
            for (int i = -1; i <= 1; i++)
                Box(t, "Stone joint", V(i * .85f, .008f, 0), V(.016f, .01f, 2.41f), art.Detail);
            if ((x * 2 + z + level) % 4 == 0)
                Box(t, "Terracotta mosaic", V(0, .017f, 0), V(.28f, .018f, .28f), art.Trim, 45f);
        }
    }

    public PlayerController Player(Vector3 at)
    {
        var root = Node(Orbital ? "Courier drone" : "Citadel courier", null, at);
        root.tag = "Player";
        var body = root.gameObject.AddComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        var hitbox = root.gameObject.AddComponent<CapsuleCollider>();
        hitbox.radius = .30f;
        hitbox.height = .84f;
        hitbox.center = V(0, .43f, 0);
        hitbox.sharedMaterial = UnityEditor.AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/Citadel/Materials/Collision.physicMaterial");
        art.Shape(root, "Contact shadow", 0, V(0, .024f, 0), V(.91f, .026f, .82f), art.Shadow);
        var model = Node("Courier model", root, Vector3.zero);
        if (Orbital)
        {
            art.Shape(model, "Faceted hull", 1, V(0, .58f, 0), V(1.12f, .42f, 1.05f), art.Pale);
            art.Shape(model, "Emblem plate", 0, V(0, .81f, .09f), V(.50f, .09f, .52f), art.Model);
            Box(model, "Optical sensor", V(0, .61f, .49f), V(.46f, .22f, .19f), art.Black);
            Box(model, "Lens", V(0, .65f, .597f), V(.32f, .082f, .04f), art.Bright);
            for (int side = -1; side <= 1; side += 2)
            {
                Box(model, "Thruster nacelle", V(side * .54f, .48f, -.04f), V(.23f, .29f, .75f), art.Model);
                Box(model, "Thruster strip", V(side * .54f, .645f, -.09f), V(.09f, .045f, .48f), art.Bright);
            }
        }
        else
        {
            art.Shape(model, "Turquoise travel cloak", 1, V(0, .43f, 0), V(.90f, .71f, .72f), art.Model);
            Primitive(model, "Face", PrimitiveType.Sphere, V(0, .83f, .10f), V(.39f, .44f, .43f), art.Pale);
            art.Shape(model, "Linen hood", 1, V(0, 1.03f, 0), V(.71f, .34f, .66f), art.Pale);
            Box(model, "Eye slit", V(0, .868f, .308f), V(.25f, .06f, .04f), art.Black);
            Box(model, "Terracotta satchel", V(.36f, .41f, -.11f), V(.18f, .30f, .24f), art.Patrol, 12);
            for (int side = -1; side <= 1; side += 2)
                Box(model, "Boot", V(side * .16f, .11f, .09f), V(.18f, .21f, .30f), art.Black);
        }
        var player = root.gameObject.AddComponent<PlayerController>();
        player.model = model;
        player.moveSpeed = 5.6f;
        return player;
    }

    public void Camp(Transform parent, Vector3 at, Vector3 lane)
    {
        var camp = Node("Caravan rug", parent, at);
        camp.rotation = Quaternion.LookRotation(lane);
        Box(camp, "Woven runner", V(0, .024f, -.1f), V(1.44f, .032f, 1.95f), art.Gate);
        for (int side = -1; side <= 1; side += 2)
        {
            Box(camp, "Woven border", V(side * .63f, .046f, -.1f), V(.060f, .012f, 1.86f), art.Pale);
            art.Shape(camp, "Supply jar", 1, V(side * .85f, .22f, -.73f),
                V(.34f, .45f, .34f), art.Spike, side * 28f);
            art.Shape(camp, "Jar rim", 0, V(side * .85f, .45f, -.73f), V(.20f, .08f, .20f), art.Trim);
        }
        for (int i = -2; i <= 2; i++)
            Box(camp, "Carpet fringe", V(i * .25f, .041f, .9f), V(.09f, .023f, .19f), art.Pale);
    }

    public EndObject Destination(Vector3 at, Vector3 approach)
    {
        var arch = Node("Sandstone exit arch", null, at);
        arch.rotation = Quaternion.LookRotation(approach);
        Box(arch, "Threshold steps", V(0, .06f, .29f), V(1.92f, .12f, 1.54f), art.Trim);
        Box(arch, "Glazed threshold", V(0, .13f, .36f), V(1.22f, .05f, 1.05f), art.Accent);
        for (int side = -1; side <= 1; side += 2)
        {
            Box(arch, "Carved pillar", V(side * .77f, .89f, .61f), V(.40f, 1.65f, .43f), art.WallFace);
            Box(arch, "Pillar foot", V(side * .77f, .20f, .61f), V(.55f, .22f, .55f), art.Shadow);
            Box(arch, "Pillar capital", V(side * .77f, 1.72f, .61f), V(.51f, .22f, .54f), art.Trim);
            Box(arch, "Jade inlay", V(side * .77f, 1.03f, .37f), V(.22f, .36f, .067f), art.Accent);
        }
        Box(arch, "Stone lintel", V(0, 1.9f, .61f), V(2.06f, .31f, .58f), art.Trim);
        Box(arch, "Jade crest", V(0, 2.16f, .53f), V(.37f, .37f, .29f), art.Accent, 45f);
        Trigger(arch, V(0, .40f, 0), V(1.55f, .80f, 1.55f));
        return arch.gameObject.AddComponent<EndObject>();
    }

    public MazeHazard Hazard(Transform parent, Vector3 at, bool alongX, char kind, int index, int level)
    {
        var threshold = Node("Stone threshold", parent, at);
        threshold.localRotation = Quaternion.Euler(0, alongX ? 0 : 90, 0);
        var t = Node(kind == 'R' ? "Carved millstone" : kind == 'P' ? "Stone teeth" : "Carved stone gate",
            parent, at);
        if (kind != 'R') t.localRotation = threshold.localRotation;

        if (kind == 'G')
        {
            Box(threshold, "Stone sill", V(0, .016f, 0), V(2.56f, .032f, .45f), art.Detail);
            for (int side = -1; side <= 1; side += 2)
                art.Shape(threshold, "Gate pier", 1, V(side * 1.24f, .22f, 0), V(.35f, .44f, .42f), art.Trim);

            Box(t, "Carved slab", V(0, .43f, 0), V(2.47f, .86f, .31f), art.Gate);
            Box(t, "Stone lintel", V(0, .89f, 0), V(2.47f, .20f, .38f), art.Gate);
            for (int i = -2; i <= 2; i++)
            {
                Box(t, "Lintel tile", V(i * .43f, 1.004f, 0), V(.16f, .026f, .16f), art.Pale, 45);
                for (int side = -1; side <= 1; side += 2)
                    Box(t, "Carved relief", V(i * .43f, .47f, side * .165f), V(.13f, .33f, .035f), art.Trim);
            }
            var gate = t.gameObject.AddComponent<DisappearingWall>();
            gate.hazardName = "You touched the stone gate.";
            gate.wallRenderers = t.GetComponentsInChildren<Renderer>();
            Trigger(t, V(0, .52f, 0), V(2.48f, 1.03f, .37f));
            return gate;
        }

        var body = t.gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        if (kind == 'R')
        {
            Box(threshold, "Millstone track", V(0, .022f, 0), V(2.48f, .043f, .72f), art.Detail);
            for (int i = -2; i <= 2; i++)
                Box(threshold, "Track inset", V(i * .46f, .051f, 0), V(.12f, .014f, .41f), art.Shadow);

            art.Shape(t, "Millstone rim", 0, V(0, .40f, 0), V(.90f, .49f, .90f), art.Patrol, 30);
            art.Shape(t, "Millstone face", 0, V(0, .68f, 0), V(.83f, .19f, .83f), art.Pale, 30);
            art.Shape(t, "Axle socket", 0, V(0, .783f, 0), V(.29f, .035f, .29f), art.Shadow);
            Box(t, "Inlaid mark", V(.22f, .797f, -.07f), V(.23f, .026f, .09f), art.Patrol, 25);
            Box(t, "Inlaid dot", V(-.13f, .797f, .247f), V(.12f, .028f, .12f), art.Black, 45);
            var hit = t.gameObject.AddComponent<SphereCollider>();
            hit.center = V(0, .42f, 0);
            hit.radius = .43f;
            hit.isTrigger = true;
            var patrol = t.gameObject.AddComponent<MovingObstacle>();
            patrol.hazardName = "The millstone hit you.";
            patrol.movementDirection = alongX ? MovingObstacle.MovementDirection.LeftRight
                : MovingObstacle.MovementDirection.FrontBack;
            patrol.initialPhase = index * .37f;
            patrol.moveSpeed += (level - 1) * .16f;
            return patrol;
        }

        Box(threshold, "Recessed trough", V(0, .027f, 0), V(2.49f, .055f, .67f), art.Shadow);
        for (int side = -1; side <= 1; side += 2)
            Box(threshold, "Trough coping", V(0, .064f, side * .30f), V(2.48f, .045f, .095f), art.Trim);

        Box(t, "Tooth bed", V(0, .19f, 0), V(2.44f, .31f, .39f), art.Spike);
        for (int i = -1; i <= 1; i++)
        {
            art.Shape(t, "Broad clay tooth", 2, V(i * .81f, .65f, 0), V(1.10f, .74f, .51f), art.Spike);
            Box(t, "Kiln-fired trim", V(i * .81f, .26f, .195f), V(.53f, .068f, .021f), art.Pale);
        }
        Trigger(t, V(0, .53f, 0), V(2.44f, 1.02f, .40f));
        var spikes = t.gameObject.AddComponent<MovingSpikes>();
        spikes.hazardName = "You stepped on the stone teeth.";
        spikes.initialPhase = index * .30f;
        return spikes;
    }

    private static void Trigger(Transform root, Vector3 center, Vector3 size)
    {
        var hitbox = root.gameObject.AddComponent<BoxCollider>();
        hitbox.center = center;
        hitbox.size = size;
        hitbox.isTrigger = true;
    }
}

