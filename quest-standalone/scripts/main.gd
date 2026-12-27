extends Node3D
## Offline-first peaceful VR exploration foundation for Kindle Fall.

const SAVE_PATH := "user://kindle_fall_save.json"
const WALK_SPEED := 2.2
const TURN_SPEED := 1.7
const DAY_LENGTH_SECONDS := 720.0
const FURNITURE_CATALOG := ["Field Cot", "Utility Table", "Workshop Console", "Storage Locker", "Seat", "Floor Lamp"]

var xr_interface: XRInterface
var xr_origin: XROrigin3D
var camera: XRCamera3D
var left_hand: XRController3D
var right_hand: XRController3D
var world_root: Node3D
var hud: Label3D
var character_preview: Node3D
var character_preview_active := false
var waiting_for_character_key := false
var character_view_key: Key = KEY_C
var sun: DirectionalLight3D
var world_environment: Environment
var stratos_sky_material: ProceduralSkyMaterial
var current_destination := "Stratos"
var home_mode := false
var discoveries: Array[String] = []
var placed_furniture: Array[Dictionary] = []
var furniture_cursor := 0
var day_clock := 0.32
var _interact_was_pressed := false
var _destination_was_pressed := false
var _day_phase_label := ""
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
    _create_character_preview()
    _setup_xr()
    _restore_furniture()
    _show_message("KINDLE FALL\nShadows of the Kyber Core\n\nExplore • Discover • Build a home\n\nLeft stick: move   Right stick: turn\nA / trigger: interact   B: destination\nF: place home furnishing")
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
    var env_node := WorldEnvironment.new()
    world_environment = Environment.new()
    world_environment.background_mode = Environment.BG_SKY
    var sky := Sky.new()
    stratos_sky_material = ProceduralSkyMaterial.new()
    stratos_sky_material.sky_top_color = Color(0.025,0.07,0.18)
    stratos_sky_material.sky_horizon_color = Color(0.22,0.35,0.48)
    stratos_sky_material.ground_bottom_color = Color(0.025,0.035,0.05)
    stratos_sky_material.ground_horizon_color = Color(0.12,0.17,0.22)
    sky.sky_material = stratos_sky_material
    world_environment.sky = sky
    world_environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    world_environment.ambient_light_color = Color(0.55,0.64,0.78)
    world_environment.ambient_light_energy = 0.65
    world_environment.fog_enabled = true
    world_environment.fog_light_color = Color(0.42,0.52,0.58)
    world_environment.fog_density = 0.0018
    env_node.environment = world_environment
    world_root.add_child(env_node)
    sun = DirectionalLight3D.new()
    sun.name = "StratosSun"
    sun.rotation_degrees = Vector3(-48, -28, 0)
    sun.light_energy = 1.25
    sun.shadow_enabled = true
    world_root.add_child(sun)
    _add_ground()
    _add_home()
    _add_landmarks()
    _add_landing_zone()
    _add_friendly_droid()
    _add_planet_holograms()
    hud = Label3D.new()
    hud.name = "WorldGuide"
    hud.text = "STRATOS  •  EXPLORATION OUTPOST"
    hud.font_size = 48
    hud.pixel_size = 0.0015
    hud.position = Vector3(0, 2.5, -4)
    hud.billboard = BaseMaterial3D.BILLBOARD_ENABLED
    world_root.add_child(hud)
    _update_day_night(0.0)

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
    # Build a walk-in shell rather than a solid block so the home is enterable.
    _box(home, Vector3(0,0.08,0), Vector3(5,0.16,4), Color(0.20,0.25,0.27), 0.82)
    _box(home, Vector3(0,2.58,0), Vector3(5.3,0.16,4.3), Color(0.08,0.14,0.19), 0.62)
    _box(home, Vector3(-2.42,1.28,0), Vector3(0.16,2.4,4), Color(0.27,0.33,0.36), 0.82)
    _box(home, Vector3(2.42,1.28,0), Vector3(0.16,2.4,4), Color(0.27,0.33,0.36), 0.82)
    _box(home, Vector3(0,1.28,-1.92), Vector3(4.7,2.4,0.16), Color(0.27,0.33,0.36), 0.82)
    # Front wall sections leave a central doorway open.
    _box(home, Vector3(-1.82,1.28,1.92), Vector3(1.35,2.4,0.16), Color(0.27,0.33,0.36), 0.82)
    _box(home, Vector3(1.82,1.28,1.92), Vector3(1.35,2.4,0.16), Color(0.27,0.33,0.36), 0.82)
    _box(home, Vector3(0,2.22,1.92), Vector3(2.3,0.52,0.16), Color(0.27,0.33,0.36), 0.82)
    _box(home, Vector3(0,0.45,2.02), Vector3(1.2,1.1,0.08), Color(0.12,0.48,0.58), 0.24)
    var sign := Label3D.new()
    sign.text = "YOUR STRATOS HOME"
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
        material.albedo_color = Color(0.20,0.27,0.27)
        material.roughness = 0.96
        rock.material_override = material
        world_root.add_child(rock)
    for i in range(5):
        var tower := MeshInstance3D.new()
        var tower_mesh := CylinderMesh.new()
        tower_mesh.top_radius = 0.24
        tower_mesh.bottom_radius = 0.42
        tower_mesh.height = 2.8 + float(i % 3) * 0.7
        tower.mesh = tower_mesh
        tower.position = Vector3(-18.0 + i * 8.5, tower_mesh.height / 2.0, -28.0)
        var tower_mat := StandardMaterial3D.new()
        tower_mat.albedo_color = Color(0.18,0.22,0.24)
        tower_mat.roughness = 0.72
        tower.material_override = tower_mat
        world_root.add_child(tower)

func _add_landing_zone() -> void:
    var pad := MeshInstance3D.new()
    var pad_mesh := CylinderMesh.new()
    pad_mesh.top_radius = 4.2
    pad_mesh.bottom_radius = 4.2
    pad_mesh.height = 0.18
    pad.mesh = pad_mesh
    pad.position = Vector3(0,0.02,12)
    var pad_mat := StandardMaterial3D.new()
    pad_mat.albedo_color = Color(0.10,0.13,0.16)
    pad_mat.metallic = 0.48
    pad_mat.roughness = 0.58
    pad.material_override = pad_mat
    world_root.add_child(pad)
    for i in range(4):
        var beacon := OmniLight3D.new()
        beacon.position = Vector3(cos(TAU * i / 4.0) * 3.5, 0.45, 12 + sin(TAU * i / 4.0) * 3.5)
        beacon.light_color = Color(0.12,0.72,0.92)
        beacon.light_energy = 0.55
        beacon.omni_range = 3.0
        world_root.add_child(beacon)

func _add_friendly_droid() -> void:
    var droid := Node3D.new()
    droid.name = "OutpostHelperDroid"
    droid.position = Vector3(3.2,0,-3.2)
    world_root.add_child(droid)
    _box(droid, Vector3(0,0.72,0), Vector3(0.72,0.95,0.58), Color(0.43,0.48,0.49), 0.38)
    _box(droid, Vector3(0,1.36,0.04), Vector3(0.56,0.43,0.5), Color(0.22,0.28,0.31), 0.32)
    var eye := MeshInstance3D.new()
    var eye_mesh := SphereMesh.new()
    eye_mesh.radius = 0.11
    eye_mesh.height = 0.22
    eye.mesh = eye_mesh
    eye.position = Vector3(0,1.38,0.31)
    var eye_mat := StandardMaterial3D.new()
    eye_mat.albedo_color = Color(0.15,0.85,1.0)
    eye_mat.emission_enabled = true
    eye_mat.emission = Color(0.08,0.65,1.0)
    eye.material_override = eye_mat
    droid.add_child(eye)
    var eye_light := OmniLight3D.new()
    eye_light.position = Vector3(0,1.38,0.38)
    eye_light.light_color = Color(0.08,0.58,1.0)
    eye_light.light_energy = 0.45
    eye_light.omni_range = 2.2
    droid.add_child(eye_light)
    var label := Label3D.new()
    label.text = "OUTPOST HELPER"
    label.font_size = 24
    label.position = Vector3(0,1.85,0)
    label.billboard = BaseMaterial3D.BILLBOARD_ENABLED
    droid.add_child(label)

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
        material.roughness = 0.22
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
    _update_day_night(delta)
    if character_preview_active and character_preview and camera:
        var view_forward := -camera.global_transform.basis.z
        view_forward.y = 0.0
        view_forward = view_forward.normalized()
        character_preview.global_position = camera.global_position + view_forward * 1.7 - Vector3(0, 1.55, 0)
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
        var inspect_held := right_hand.is_button_pressed("grip")
        _set_character_preview(inspect_held)
        if character_preview_active:
            character_preview.rotate_y(-turn * TURN_SPEED * delta)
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
        if Input.is_action_just_pressed("place_furniture"):
            _place_next_furniture()
        if Input.is_action_just_pressed("remap_character_view"):
            waiting_for_character_key = true
            _show_message("REMAP CHARACTER VIEW\nPress any keyboard key to assign it.\nHold the new key to inspect your character.")
        _set_character_preview(Input.is_action_pressed("character_view"))
        if character_preview_active:
            character_preview.rotate_y(-turn * TURN_SPEED * delta)
    var forward := -xr_origin.global_transform.basis.z
    var right := xr_origin.global_transform.basis.x
    var travel := right*move.x - forward*move.y
    travel.y = 0
    if travel.length() > 1.0:
        travel = travel.normalized()
    xr_origin.global_position += travel * WALK_SPEED * delta
    xr_origin.rotate_y(turn * TURN_SPEED * delta)

func _create_character_preview() -> void:
    # Lightweight inspection avatar. Hold the assigned button to show it.
    character_preview = Node3D.new()
    character_preview.name = "CharacterInspectionAvatar"
    character_preview.visible = false
    world_root.add_child(character_preview)
    _box(character_preview, Vector3(0,1.05,0), Vector3(0.62,0.82,0.34), Color(0.16,0.22,0.30), 0.55)
    _box(character_preview, Vector3(0,1.57,0), Vector3(0.44,0.42,0.40), Color(0.30,0.34,0.38), 0.42)
    _box(character_preview, Vector3(-0.43,1.08,0), Vector3(0.18,0.76,0.20), Color(0.24,0.29,0.34), 0.62)
    _box(character_preview, Vector3(0.43,1.08,0), Vector3(0.18,0.76,0.20), Color(0.24,0.29,0.34), 0.62)
    _box(character_preview, Vector3(-0.17,0.40,0), Vector3(0.22,0.72,0.25), Color(0.12,0.16,0.22), 0.68)
    _box(character_preview, Vector3(0.17,0.40,0), Vector3(0.22,0.72,0.25), Color(0.12,0.16,0.22), 0.68)
    var visor := MeshInstance3D.new()
    var visor_mesh := BoxMesh.new()
    visor_mesh.size = Vector3(0.34,0.10,0.035)
    visor.mesh = visor_mesh
    visor.position = Vector3(0,1.62,0.215)
    var visor_material := StandardMaterial3D.new()
    visor_material.albedo_color = Color(0.04,0.55,0.78)
    visor_material.emission_enabled = true
    visor_material.emission = Color(0.02,0.24,0.42)
    visor.material_override = visor_material
    character_preview.add_child(visor)

func _set_character_preview(held: bool) -> void:
    if not character_preview:
        return
    if held and not character_preview_active:
        character_preview_active = true
        character_preview.visible = true
        _show_message("CHARACTER INSPECTION\nHold your assigned button to inspect.\nUse the right stick to rotate and view every side.")
    elif not held and character_preview_active:
        character_preview_active = false
        character_preview.visible = false
        _show_message("STRATOS  •  EXPLORATION OUTPOST")

func _input(event: InputEvent) -> void:
    if waiting_for_character_key and event is InputEventKey and event.pressed and not event.echo:
        var key_event := InputEventKey.new()
        key_event.physical_keycode = event.physical_keycode
        InputMap.action_erase_events("character_view")
        InputMap.action_add_event("character_view", key_event)
        character_view_key = event.physical_keycode
        waiting_for_character_key = false
        _show_message("CHARACTER VIEW BUTTON SET\nHold %s to inspect your character." % OS.get_keycode_string(character_view_key))
        get_viewport().set_input_as_handled()

func _update_day_night(delta: float) -> void:
    day_clock = fposmod(day_clock + delta / DAY_LENGTH_SECONDS, 1.0)
    var angle := day_clock * TAU
    var daylight := clampf(sin(angle) * 0.5 + 0.5, 0.035, 1.0)
    if sun:
        sun.rotation_degrees = Vector3(-90.0 + day_clock * 360.0, -28.0, 0.0)
        sun.light_energy = lerpf(0.08, 1.35, daylight)
        sun.light_color = Color(1.0,0.72,0.48).lerp(Color(1.0,0.96,0.86), daylight)
    if world_environment:
        world_environment.ambient_light_energy = lerpf(0.16,0.72,daylight)
        world_environment.ambient_light_color = Color(0.10,0.16,0.28).lerp(Color(0.58,0.66,0.78), daylight)
        world_environment.fog_light_color = Color(0.08,0.12,0.22).lerp(Color(0.42,0.52,0.58), daylight)
    if stratos_sky_material:
        stratos_sky_material.sky_top_color = Color(0.006,0.012,0.04).lerp(Color(0.025,0.07,0.18), daylight)
        stratos_sky_material.sky_horizon_color = Color(0.035,0.045,0.09).lerp(Color(0.22,0.35,0.48), daylight)
    var phase := "NIGHT" if daylight < 0.18 else ("DAWN / DUSK" if daylight < 0.48 else "DAY")
    if phase != _day_phase_label:
        _day_phase_label = phase
        if hud and not home_mode:
            hud.text = "STRATOS  •  %s  •  OUTPOST" % phase

func _interact() -> void:
    if home_mode:
        _place_next_furniture()
    else:
        _toggle_home()

func _toggle_home() -> void:
    home_mode = not home_mode
    if home_mode:
        xr_origin.global_position = Vector3(0,0,-5.8)
        _show_message("PERSONAL HOME\nA / trigger places the next furnishing.\nDesktop: F places furniture.\nYour placements save locally.")
    else:
        _show_message("STRATOS\nExplore the outpost and discover new locations.")

func _place_next_furniture() -> void:
    if not home_mode:
        return
    var kind: String = FURNITURE_CATALOG[furniture_cursor % FURNITURE_CATALOG.size()]
    var slot := placed_furniture.size()
    var x := -1.5 + float(slot % 4) * 1.0
    var z := -1.25 + float(int(slot / 4)) * 0.72
    var record := {"kind":kind,"x":x,"y":0.0,"z":z}
    placed_furniture.append(record)
    _create_furniture_item(kind, Vector3(x,0,z))
    furniture_cursor += 1
    _save_game()
    _show_message("HOME WORKSHOP\nPlaced: %s\nTotal furnishings: %d" % [kind, placed_furniture.size()])

func _create_furniture_item(kind: String, position: Vector3) -> void:
    var home := world_root.get_node_or_null("PersonalHome")
    if not home:
        return
    var item := Node3D.new()
    item.name = "Furniture_" + str(placed_furniture.size())
    item.position = position
    home.add_child(item)
    match kind:
        "Field Cot":
            _box(item, Vector3(0,0.28,0), Vector3(1.55,0.25,0.72), Color(0.20,0.27,0.31), 0.9)
            _box(item, Vector3(0,0.43,-0.23), Vector3(1.5,0.12,0.12), Color(0.46,0.48,0.43), 0.95)
        "Utility Table":
            _box(item, Vector3(0,0.65,0), Vector3(1.25,0.12,0.78), Color(0.25,0.31,0.33), 0.48)
            for x in [-0.5,0.5]:
                for z in [-0.28,0.28]:
                    _box(item, Vector3(x,0.32,z), Vector3(0.09,0.62,0.09), Color(0.18,0.22,0.24), 0.4)
        "Workshop Console":
            _box(item, Vector3(0,0.48,0), Vector3(1.1,0.9,0.62), Color(0.16,0.22,0.26), 0.42)
            _box(item, Vector3(0,1.02,-0.12), Vector3(0.92,0.42,0.06), Color(0.06,0.42,0.56), 0.22)
        "Storage Locker":
            _box(item, Vector3(0,0.72,0), Vector3(0.82,1.42,0.72), Color(0.31,0.35,0.36), 0.52)
            _box(item, Vector3(0.25,0.72,0.38), Vector3(0.08,0.12,0.035), Color(0.12,0.72,0.82), 0.25)
        "Seat":
            _box(item, Vector3(0,0.48,0), Vector3(0.72,0.16,0.68), Color(0.30,0.23,0.17), 0.92)
            _box(item, Vector3(0,0.88,-0.25), Vector3(0.72,0.72,0.14), Color(0.27,0.21,0.17), 0.9)
        "Floor Lamp":
            _box(item, Vector3(0,0.9,0), Vector3(0.09,1.8,0.09), Color(0.24,0.28,0.29), 0.42)
            var glow := OmniLight3D.new()
            glow.position = Vector3(0,1.78,0)
            glow.light_color = Color(0.55,0.78,1.0)
            glow.light_energy = 0.65
            glow.omni_range = 4.0
            item.add_child(glow)

func _restore_furniture() -> void:
    for record in placed_furniture:
        if record is Dictionary:
            var kind := str(record.get("kind","Seat"))
            var pos := Vector3(float(record.get("x",0.0)),float(record.get("y",0.0)),float(record.get("z",0.0)))
            _create_furniture_item(kind,pos)
    furniture_cursor = placed_furniture.size()

func _cycle_destination() -> void:
    var index := 0
    for i in range(planet_data.size()):
        if planet_data[i].name == current_destination:
            index = i
            break
    index = (index + 1) % planet_data.size()
    current_destination = planet_data[index].name
    _mark_discovered(current_destination)
    _show_message("NAVIGATION DESTINATION\n%s\n%s\n\nDestination selected. Planet landing and flight systems are a later milestone." % [current_destination, planet_data[index].kind])

func _mark_discovered(place: String) -> void:
    if not discoveries.has(place):
        discoveries.append(place)
        _save_game()

func _show_message(message: String) -> void:
    if hud:
        hud.text = message

func _save_game() -> void:
    var data := {"destination":current_destination,"discoveries":discoveries,"home_mode":home_mode,"furniture":placed_furniture}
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
        var saved_items = parsed.get("furniture",[])
        if saved_items is Array:
            placed_furniture.assign(saved_items)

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
    _add_key_action("place_furniture", KEY_F)
    _add_key_action("character_view", KEY_C)
    _add_key_action("remap_character_view", KEY_K)

func _add_key_action(action_name: String, keycode: Key) -> void:
    if not InputMap.has_action(action_name):
        InputMap.add_action(action_name)
    var event := InputEventKey.new()
    event.physical_keycode = keycode
    InputMap.action_add_event(action_name, event)
