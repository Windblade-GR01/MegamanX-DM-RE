using System.Collections.Generic;
using SFML.Graphics;
using SFML.Graphics.Glsl;

namespace MMXOnline;

public class ShaderWrapper
{
	private Shader shader;

	public Dictionary<string, Texture> textureUniforms = new Dictionary<string, Texture>();

	public Dictionary<string, float> floatUniforms = new Dictionary<string, float>();

	public Dictionary<string, Vec4> vec4Uniforms = new Dictionary<string, Vec4>();

	public Dictionary<string, int> intUniforms = new Dictionary<string, int>();

	public ShaderWrapper(string shaderName)
	{
		shader = Global.shaders[shaderName];
	}

	public void SetUniform(string key, Texture texture)
	{
		textureUniforms[key] = texture;
	}

	public void SetUniform(string key, float val)
	{
		floatUniforms[key] = val;
	}

	public void SetUniform(string key, Vec4 vec4)
	{
		vec4Uniforms[key] = vec4;
	}

	public void SetUniform(string key, int val)
	{
		intUniforms[key] = val;
	}

	public Shader getShader()
	{
		foreach (KeyValuePair<string, Texture> kvp4 in textureUniforms)
		{
			shader.SetUniform(kvp4.Key, kvp4.Value);
		}
		foreach (KeyValuePair<string, float> kvp3 in floatUniforms)
		{
			shader.SetUniform(kvp3.Key, kvp3.Value);
		}
		foreach (KeyValuePair<string, Vec4> kvp2 in vec4Uniforms)
		{
			shader.SetUniform(kvp2.Key, kvp2.Value);
		}
		foreach (KeyValuePair<string, int> kvp in intUniforms)
		{
			shader.SetUniform(kvp.Key, kvp.Value);
		}
		return shader;
	}
}
