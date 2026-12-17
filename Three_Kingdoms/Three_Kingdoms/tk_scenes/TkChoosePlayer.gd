extends TextureRect

const FRAMES = preload("res://Three_Kingdoms/tk_scenes/choose_frames.res")

var _elapsed := 0.0
var _shown_frame := -1
var _video_texture: ImageTexture


func _ready() -> void:
	_show_frame(0)


func _process(delta: float) -> void:
	if not is_visible_in_tree():
		return
	var frame_count := FRAMES.offsets.size() - 1
	if frame_count <= 0:
		return
	_elapsed = fmod(_elapsed + delta, frame_count / FRAMES.fps)
	var frame := mini(int(_elapsed * FRAMES.fps), frame_count - 1)
	if frame != _shown_frame:
		_show_frame(frame)


func _show_frame(frame: int) -> void:
	var data := FRAMES.frame_bytes.slice(FRAMES.offsets[frame], FRAMES.offsets[frame + 1])
	var image := Image.new()
	var err := image.load_webp_from_buffer(data)
	if err != OK:
		push_error("Failed to decode character select frame %d: %s" % [frame, error_string(err)])
		return
	if _video_texture == null:
		_video_texture = ImageTexture.create_from_image(image)
		texture = _video_texture
	else:
		_video_texture.update(image)
	_shown_frame = frame
