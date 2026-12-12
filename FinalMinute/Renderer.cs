using System;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
namespace FinalMinute;

// OpenGL 3.3 compatibility profile: immediate-mode vertices feed GLSL attributes.
// Every primitive passes through the vertex and fragment shaders below.
public sealed class Renderer : IDisposable
{
    private readonly int program, modelLocation, projectionLocation;
    private Matrix4 model = Matrix4.Identity;
    public Renderer()
    {
        const string vs = @"#version 120
uniform mat4 uProjection;
uniform mat4 uModel;
varying vec4 vColor;
void main(){ gl_Position = uProjection * uModel * gl_Vertex; vColor = gl_Color; gl_PointSize = 3.0; }";
        const string fs = @"#version 120
varying vec4 vColor;
void main(){ gl_FragColor = vColor; }";
        int v=Compile(ShaderType.VertexShader,vs), f=Compile(ShaderType.FragmentShader,fs);
        program=GL.CreateProgram(); GL.AttachShader(program,v); GL.AttachShader(program,f); GL.LinkProgram(program);
        GL.GetProgram(program,GetProgramParameterName.LinkStatus,out int linked);
        if(linked==0) throw new Exception("Shader link: " + GL.GetProgramInfoLog(program));
        GL.DeleteShader(v); GL.DeleteShader(f); GL.UseProgram(program);
        modelLocation=GL.GetUniformLocation(program,"uModel"); projectionLocation=GL.GetUniformLocation(program,"uProjection");
        Matrix4 proj=Matrix4.CreateOrthographicOffCenter(0,1600,0,900,-1,1); GL.UniformMatrix4(projectionLocation,false,ref proj); SetModel(Matrix4.Identity);
        GL.Enable(EnableCap.Blend); GL.BlendFunc(BlendingFactor.SrcAlpha,BlendingFactor.OneMinusSrcAlpha);
    }
    private static int Compile(ShaderType type,string source)
    {
        int shader=GL.CreateShader(type); GL.ShaderSource(shader,source); GL.CompileShader(shader);
        GL.GetShader(shader,ShaderParameter.CompileStatus,out int ok); if(ok==0) throw new Exception(type+": "+GL.GetShaderInfoLog(shader)); return shader;
    }
    public void SetModel(Matrix4 m) { model=m; GL.UniformMatrix4(modelLocation,false,ref model); }
    public void Identity() => SetModel(Matrix4.Identity);
    public void Transform(float x,float y,float sx=1,float sy=1,float rotation=0)
    {
        // Matrices are constructed row-major by OpenTK and transposed by OpenGL's interpretation.
        SetModel(Matrix4.CreateScale(sx,sy,1) * Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(rotation)) * Matrix4.CreateTranslation(x,y,0));
    }
    public void Shear(float x,float y,float amount)
    {
        var m=Matrix4.Identity; m.M21=amount; SetModel(m*Matrix4.CreateTranslation(x,y,0));
    }
    public static void Color(float r,float g,float b,float a=1) => GL.Color4(r,g,b,a);
    public static void Rect(float x,float y,float w,float h)
    { GL.Begin(PrimitiveType.TriangleStrip); GL.Vertex2(x,y); GL.Vertex2(x+w,y); GL.Vertex2(x,y+h); GL.Vertex2(x+w,y+h); GL.End(); }
    public static void Gradient(float x,float y,float w,float h,float[] bottom,float[] top)
    { GL.Begin(PrimitiveType.TriangleStrip); GL.Color4(bottom[0],bottom[1],bottom[2],bottom[3]); GL.Vertex2(x,y); GL.Vertex2(x+w,y); GL.Color4(top[0],top[1],top[2],top[3]); GL.Vertex2(x,y+h); GL.Vertex2(x+w,y+h); GL.End(); }
    public static void Tri(float x1,float y1,float x2,float y2,float x3,float y3)
    { GL.Begin(PrimitiveType.Triangles); GL.Vertex2(x1,y1); GL.Vertex2(x2,y2); GL.Vertex2(x3,y3); GL.End(); }
    public static void Line(float x1,float y1,float x2,float y2,float width=1)
    { GL.LineWidth(width); GL.Begin(PrimitiveType.Lines); GL.Vertex2(x1,y1); GL.Vertex2(x2,y2); GL.End(); }
    public static void Ellipse(float x,float y,float rx,float ry,int segments=36)
    { GL.Begin(PrimitiveType.TriangleFan); GL.Vertex2(x,y); for(int i=0;i<=segments;i++){double a=i*Math.PI*2/segments; GL.Vertex2(x+rx*Math.Cos(a),y+ry*Math.Sin(a));} GL.End(); }
    public static void Circle(float x,float y,float radius,int segments=36)=>Ellipse(x,y,radius,radius,segments);
    public static void Ring(float x,float y,float rx,float ry,float width=2,int segments=48)
    { GL.LineWidth(width); GL.Begin(PrimitiveType.LineLoop); for(int i=0;i<segments;i++){ double a=i*Math.PI*2/segments; GL.Vertex2(x+rx*Math.Cos(a),y+ry*Math.Sin(a)); } GL.End(); }
    public static void Polyline(float[] xy,float width=1)
    { GL.LineWidth(width); GL.Begin(PrimitiveType.LineStrip); for(int i=0;i<xy.Length;i+=2) GL.Vertex2(xy[i],xy[i+1]); GL.End(); }
    public static void Points(float[] xy,float size=3)
    { GL.PointSize(size); GL.Begin(PrimitiveType.Points); for(int i=0;i<xy.Length;i+=2) GL.Vertex2(xy[i],xy[i+1]); GL.End(); }
    public void Dispose(){ GL.UseProgram(0); GL.DeleteProgram(program); }
}
