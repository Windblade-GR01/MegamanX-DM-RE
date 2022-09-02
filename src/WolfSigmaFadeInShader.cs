using SFML.Graphics;

namespace MMXOnline;

public class WolfSigmaFadeInShader
{
	public Shader shader;

	private float fadeTime = 0.2f;

	public WolfSigmaFadeInShader()
	{
		shader = Helpers.cloneShaderSafe("fadein");
	}

	public void update()
	{
		if (shader != null)
		{
			fadeTime += Global.spf * 0.5f;
			float actualFadeTime = ((fadeTime < 0.2f) ? 0f : ((fadeTime >= 0.2f && fadeTime < 0.4f) ? 0.2f : ((fadeTime >= 0.4f && fadeTime < 0.6f) ? 0.4f : ((fadeTime >= 0.6f && fadeTime < 0.8f) ? 0.6f : ((!(fadeTime >= 0.8f) || !(fadeTime < 1f)) ? 1f : 0.8f)))));
			shader.SetUniform("fadeTime", actualFadeTime);
			if (fadeTime > 1f)
			{
				shader = null;
			}
		}
	}
}
