extends Area2D
const DMG = 5

# When a body (player) enters this Area2D node, player takes damage
# Needs a collision 2D node to be a child of area so line below can be activiated
func _on_body_entered(body):
	body.hp -= DMG
