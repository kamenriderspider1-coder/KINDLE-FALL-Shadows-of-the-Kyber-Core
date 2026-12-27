extends Node3D
## Peaceful VR exploration foundation: Stratos, home, destinations, local saves.

const SAVE_PATH := "user://kindle_fall_save.json"
const WALK_SPEED := 2.2
const TURN_SPEED := 1.7

var xr_interface: XRInterface
var xr_origin: XROrigin3D
var camera: XRCamera3D
var left_hand: XRController3D
var right_hand: XRController3D
var world_root: Node3D
var hud: Label3D
var current_destination := "Stratos"
var home_mode := false
var discoveries: Array[String] = []
var _interact_was_pressed := false
var _destination_was_pressed := false
var planet_data := [
    {"name":"Stratos","kind":"Temperate homeworld","color":Color(0.18,0.48,0.32)},
    {"name":"Veyra","kind":"Crystal highlands","color":Color(0.30,0.62,0.82)},
    {"name":"Nivara","kind":"Snow and aurora","color":Color(0.68,0.82,0.94)},
    {"name":"Kharos","kind":"Red desert","color":Color(0.72,0.31,0.17)},
    {"name":"Pelagia","kind":"Ocean world","color":Color(0.08,0.32,0.68)}
]

func _ready() -> void:
    _ensure_desktop_actions()
    _load_save()
    _build_world()
    _setup_xr()
    _show_message("KINDLE FALL\nShadows of the Kyber Core\n\nExplore • Discover • Build a home\n\nLeft stick: move   Right stick: turn\nA / trigger: interact   B: destination")
    _mark_discovered("Stratos")

func _setup_xr() -> void:
    xr_interface = XRServer.find_interface("OpenXR")
    if xr_interface and xr_interface.is_initialized():
        get_viewport().use_xr = true
    elif xr_interface and xr_interface.initialize():
        get_viewport().use_xr = true
    else:
        push_warning("OpenXR runtime not found. Desktop preview controls remain available.")
    xr_origin = XROrigin3D.new()
    xr_origin.name = "XROrigin3D"
    add_child(xr_origin)
    camera = XRCamera3D.new()
    camera.position = Vector3(0, 1.65, 0)
    xr_origin.add_child(camera)
    left_hand = XRController3D.new()
    left_hand.tracker = "left_hand"
    left_hand.name = "LeftController"
    xr_origin.add_child(left_hand)
    right_hand = XRController3D.new()
    right_hand.tracker = "right_hand"
    right_hand.name = "RightController"
    xr_origin.add_child(right_hand)

func _build_world() -> void:
    world_root = Node3D.new()
    world_root.name = "World"
    add_child(world_root)
    var env := WorldEnvironment.new()
    var environment := Environment.new()
    environment.background_mode = Environment.BG_SKY
    var sky := Sky.new()
    var sky_material := ProceduralSkyMaterial.new()
    sky_material.sky_top_color = Color(0.025,0.07,0.18)
    sky_material.sky_horizon_color = Color(0.22,0.35,0.48)
    sky_material.ground_bottom_color = Color(0.025,0.035,0.05)
    sky_material.ground_horizon_color = Color(0.12,0.17,0.22)
    sky.sky_material = sky_material
    environment.sky = sky
    environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    environment.ambient_light_color = Color(0.55,0.64,0.78)
    environment.ambient_light_energy = 0.65
    env.environment = environment
    world_root.add_child(env)
    var sun := DirectionalLight3D.new()
    sun.rotation_degrees = Vector3(-48, -28, 0)
    sun.light_energy = 1.25
    world_root.add_child(sun)
    _add_ground()
    _add_home()
    _add_landmarks()
    _add_planet_holograms()
    hud = Label3D.new()
    hud.name = "WorldGuide"
    hud.text = "STRATOS  •  EXPLORATION OUTPOST"
    hud.font_size = 48
    hud.pixel_size = 0.0015
    hud.position = Vector3(0, 2.5, -4)
    hud.billboard = BaseMaterial3D.BILLBOARD_ENABLED
    world_root.add_child(hud)

func _add_ground() -> void:
    var ground := MeshInstance3D.new()
    var plane := PlaneMesh.new()
    plane.size = Vector2(100,100)
    ground.mesh = plane
    ground.position.y = -0.08
    var mat := StandardMaterial3D.new()
    mat.albedo_color = Color(0.16,0.24,0.19)
    mat.roughness = 1.0
    ground.material_override = mat
    world_root.add_child(ground)

func _add_home() -> void:
    var home := Node3D.new()
    home.name = "PersonalHome"
    home.position = Vector3(0,0,-7)
    world_root.add_child(home)
    _box(home, Vector3(0,1.25,0), Vector3(5,2.5,4), Color(0.34,0.39,0.43), 0.7)
    _box(home, Vector3(0,2.58,0), Vector3(5.3,0.16,4.3), Color(0.12,0.19,0.25), 0.6)
    _box(home, Vector3(0,0.45,2.04), Vector3(1.2,1.1,0.12), Color(0.18,0.58,0.72), 0.25)
    _box(home, Vector3(-1.55,0.42,-1.0), Vector3(1.0,0.12,0.7), Color(0.42,0.27,0.16), 0.9)
    _box(home, Vector3(-1.55,0.82,-1.0), Vector3(0.12,0.7,0.12), Color(0.3,0.34,0.38), 0.7)
    _box(home, Vector3(1.5,0.38,-1.0), Vector3(0.75,0.75,0.75), Color(0.24,0.35,0.4), 0.8)
    var sign := Label3D.new()
    sign.text = "YOUR HOME"
    sign.font_size = 40
    sign.position = Vector3(0,2.0,2.13)
    sign.billboard = BaseMaterial3D.BILLBOARD_ENABLED
    home.add_child(sign)

func _add_landmarks() -> void:
    for i in range(12):
        var angle := TAU * float(i) / 12.0
        var p := Vector3(cos(angle)*12.0, 0.0, sin(angle)*12.0)
        var rock := MeshInstance3D.new()
        var mesh := CylinderMesh.new()
        mesh.top_radius = 0.15
        mesh.bottom_radius = 0.55
        mesh.height = randf_range(1.2,3.2)
        rock.mesh = mesh
        rock.position = p + Vector3(0,mesh.height/2.0,0)
        rock.rotation.z = randf_range(-0.18,0.18)
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.27,0.34,0.32)
        rock.material_override = material
        world_root.add_child(rock)

func _add_planet_holograms() -> void:
    for i in range(planet_data.size()):
        var data: Dictionary = planet_data[i]
        var body := MeshInstance3D.new()
        var sphere := SphereMesh.new()
        sphere.radius = 0.55
        sphere.height = 1.1
        body.mesh = sphere
        var material := StandardMaterial3D.new()
        material.albedo_color = data.color
        material.emission_enabled = true
        material.emission = data.color * 0.28
        body.material_override = material
        body.position = Vector3(-4.5 + i*2.25, 2.1, -3.5)
        body.name = "Destination_" + data.name
        world_root.add_child(body)
        var label := Label3D.new()
        label.text = data.name
        label.font_size = 34
        label.position = body.position + Vector3(0,-0.9,0)
        label.billboard = BaseMaterial3D.BILLBOARD_ENABLED
        world_root.add_child(label)

func _box(parent: Node3D, pos: Vector3, dimensions: Vector3, tint: Color, rough: float) -> void:
    var item := MeshInstance3D.new()
    var mesh := BoxMesh.new()
    mesh.size = dimensions
    item.mesh = mesh
    item.position = pos
    var material := StandardMaterial3D.new()
    material.albedo_color = tint
    material.roughness = rough
    item.material_override = material
    parent.add_child(item)

func _process(delta: float) -> void:
    if not xr_origin:
        return
    var move := Vector2.ZERO
    var turn := 0.0
    if left_hand and left_hand.get_is_active():
        move = left_hand.get_vector2("primary")
    if right_hand and right_hand.get_is_active():
        turn = right_hand.get_vector2("primary").x
        var interact_pressed := right_hand.is_button_pressed("trigger") or right_hand.is_button_pressed("ax_button")
        var destination_pressed := right_hand.is_button_pressed("by_button")
        if interact_pressed and not _interact_was_pressed:
            _interact()
        if destination_pressed and not _destination_was_pressed:
            _cycle_destination()
        _interact_was_pressed = interact_pressed
        _destination_was_pressed = destination_pressed
    if not get_viewport().use_xr:
        move = Input.get_vector("move_left","move_right","move_forward","move_back")
        turn = Input.get_axis("turn_right","turn_left")
        if Input.is_action_just_pressed("interact"):
            _interact()
        if Input.is_action_just_pressed("next_destination"):
            _cycle_destination()
        if Input.is_action_just_pressed("home"):
            _toggle_home()
    var forward := -xr_origin.global_transform.basis.z
    var right := xr_origin.global_transform.basis.x
    var travel := right*move.x - forward*move.y
    travel.y = 0
    if travel.length() > 1.0:
        travel = travel.normalized()
    xr_origin.global_position += travel * WALK_SPEED * delta
    xr_origin.rotate_y(turn * TURN_SPEED * delta)

func _interact() -> void:
    if home_mode:
        _show_message("HOME BUILDER\nYour personal space is ready. Furniture placement and room editing are planned next.")
    else:
        _toggle_home()

func _toggle_home() -> void:
    home_mode = not home_mode
    if home_mode:
        xr_origin.global_position = Vector3(0,0,-4.5)
        _show_message("PERSONAL HOME\nWelcome to your home on Stratos. Home customization prototype.")
    else:
        _show_message("STRATOS\nExplore the outpost and discover new locations.")

func _cycle_destination() -> void:
    var index := 0
    for i in range(planet_data.size()):
        if planet_data[i].name == current_destination:
            index = i
            break
    index = (index + 1) % planet_data.size()
    current_destination = planet_data[index].name
    _mark_discovered(current_destination)
    _show_message("NAVIGATION DESTINATION\n%s\n%s\n\nDestination selected." % [current_destination, planet_data[index].kind])

func _mark_discovered(place: String) -> void:
    if not discoveries.has(place):
        discoveries.append(place)
        _save_game()

func _show_message(message: String) -> void:
    if hud:
        hud.text = message

func _save_game() -> void:
    var data := {"destination":current_destination,"discoveries":discoveries,"home_mode":home_mode}
    var file := FileAccess.open(SAVE_PATH, FileAccess.WRITE)
    if file:
        file.store_string(JSON.stringify(data))
        file.close()

func _load_save() -> void:
    if not FileAccess.file_exists(SAVE_PATH):
        return
    var file := FileAccess.open(SAVE_PATH, FileAccess.READ)
    if not file:
        return
    var parsed = JSON.parse_string(file.get_as_text())
    file.close()
    if parsed is Dictionary:
        current_destination = str(parsed.get("destination","Stratos"))
        discoveries.assign(parsed.get("discoveries",[]))

func _exit_tree() -> void:
    _save_game()

func _ensure_desktop_actions() -> void:
    _add_key_action("move_forward", KEY_W)
    _add_key_action("move_back", KEY_S)
    _add_key_action("move_left", KEY_A)
    _add_key_action("move_right", KEY_D)
    _add_key_action("turn_left", KEY_LEFT)
    _add_key_action("turn_right", KEY_RIGHT)
    _add_key_action("interact", KEY_E)
    _add_key_action("next_destination", KEY_N)
    _add_key_action("home", KEY_H)

func _add_key_action(action_name: String, keycode: Key) -> void:
    if not InputMap.has_action(action_name):
        InputMap.add_action(action_name)
    var event := InputEventKey.new()
    event.physical_keycode = keycode
    InputMap.action_add_event(action_name, event)
