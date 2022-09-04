using System;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class EnterTextMenu : IMainMenu
{
	public string message;

	public string text = "";

	public float blinkTime;

	private Action<string> submitAction;

	public int maxLength;

	public bool allowEmpty;

	public EnterTextMenu(string message, int maxLength, Action<string> submitAction, bool allowEmpty = false)
	{
		this.message = message;
		this.maxLength = maxLength;
		this.submitAction = submitAction;
		this.allowEmpty = allowEmpty;
	}

	public void update()
	{
		blinkTime += Global.spf;
		if (blinkTime >= 1f)
		{
			blinkTime = 0f;
		}
		text = Helpers.getTypedString(text, maxLength);
		if (Global.input.isPressed(Keyboard.Key.Enter) && (allowEmpty || !string.IsNullOrWhiteSpace(text.Trim())))
		{
			text = Helpers.censor(text);
			submitAction(text);
		}
	}

	public void render()
	{
		float top = 89.6f;
		DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Color.Black, 0f, 1000000L, isWorldPos: false);
		Helpers.drawTextStd(message, 149f, top, Alignment.Center);
		float xPos = 98.340004f;
		Helpers.drawTextStd(text, xPos, 20f + top);
		if (blinkTime >= 0.5f)
		{
			float width = Helpers.measureTextStd(TCat.Default, text).x;
			Helpers.drawTextStd("<", xPos + width + 3f, 20f + top);
		}
		Helpers.drawTextStd("Press Enter to continue", 149f, 40f + top, Alignment.Center);
	}
}
