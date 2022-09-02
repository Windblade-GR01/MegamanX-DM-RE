using SFML.Window;

namespace MMXOnline;

public class JoystickInfo
{
	public uint id;

	public string name;

	public JoystickInfo(uint id)
	{
		this.id = id;
		name = Joystick.GetIdentification(id).Name;
	}
}
