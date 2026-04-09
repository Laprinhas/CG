using System;
using System.IO;
using System.Numerics;

public class Program{
    public static void Main(){

        string frame = "";
        Sphere[] spheres ={
            new Sphere(new Vector3(35, 50, 50), 25, new Color(255, 0, 0)), // Vermelho
            new Sphere(new Vector3(55, 80, 30), 15, new Color(0, 255, 0)),  // Verde
            new Sphere(new Vector3(65, 50, 20), 20, new Color(0, 0, 255))  // Azul
        };
        Ray ray = new Ray(Vector3.ZERO, Vector3.FORWARD);
        Light light = new Light(new Vector3(0, -80, -20), 1);
        for (int y = 0; y < Constants.HEIGHT; y++){
            for (int x = 0; x < Constants.WIDTH; x++){
                ray.SetPosition(x, y, 0);
                frame += Trace.GetColor(ray, light, spheres);
            }
            frame += "\n";
        }
        FileManager.SaveImage(frame);
    }
}

public class FileManager{
    //PPM
    //P1 = preto e branco, P2 = tons de cinza, P3 = colorido
    const string COLOR_MODE = "P3";
    const string FILE_NAME = "image.ppm";
    public static void SaveImage(string data){
        string header = COLOR_MODE + "\n" + Constants.HEIGHT + " " + Constants.WIDTH + "\n" + Constants.MAX_COLOR + "\n";
        string file = header + data;
        File.WriteAllText(FILE_NAME, file);
    }
}

public class Constants{
    public static int WIDTH = 100;
    public static int HEIGHT = 100;
    public static int MAX_COLOR = 255;
    public static int INFINITY = 999999999;
}

public class Background{
    public static string GetColor(int x, int y){
        int w = x / (Constants.WIDTH / 15);
        int h = y / (Constants.HEIGHT / 15);
        int pattern = (w + h) % 2;
        int r = pattern * Constants.MAX_COLOR;
        int g = pattern * Constants.MAX_COLOR / 2;
        int b = pattern * Constants.MAX_COLOR / 4;
        return r + " " + g + " " + b + " ";
    }
}

public class Sphere{
    public Vector3 center;
    public float radius;
    public Color color;

    public Sphere(Vector3 center, float radius, Color color){
        this.center = center;
        this.radius = radius;
        this.color = color;
    }

    public bool Intersect(Ray ray, ref float t0, ref float t1){
        Vector3 d = center - ray.origin;
        float tca = Vector3.Dot(d, ray.direction);
        if (tca < 0) return false;
        float d2 = Vector3.Dot(d, d) - tca * tca;
        if (d2 > radius * radius) return false;
        float thc = MathF.Sqrt(radius * radius - d2);
        t0 = tca - thc;
        t1 = tca + thc;
        return true;
    }

    public string GetColor(){
        return color.ToString();
    }
}

public class Ray{
    public Vector3 origin;
    public Vector3 direction;
    public Ray(Vector3 origin, Vector3 direction){
        this.origin = origin;
        this.direction = direction;
    }

    public void SetPosition(float x, float y, float z){
        origin.x = x;
        origin.y = y;
        origin.z = z;
    }
}

public class Trace{
    public static string GetColor(Ray ray, Light light, Sphere[] spheres){
        float hit = Constants.INFINITY;
        int obj_index = -1;
        for (int i = 0; i < spheres.Length; i++){
            float t0 = Constants.INFINITY;
            float t1 = Constants.INFINITY;
            if (spheres[i].Intersect(ray, ref t0, ref t1)){
                if (t0 < hit){
                    hit = t0;
                    obj_index = i;
                }
            }
        }
        if(obj_index == -1){
            return Background.GetColor((int)ray.origin.x, (int)ray.origin.y);
        }

        //Modelo de Phong
        Vector3 hit_point = ray.origin + ray.direction * hit;
        Vector3 normal = hit_point - spheres[obj_index].center;
        normal = Vector3.Normalize(normal);
        Vector3 light_dir = light.position - hit_point;
        light_dir = Vector3.Normalize(light_dir);
        float NdotL = Vector3.Dot(normal, light_dir);
        float diffuse_factor = NdotL > 0 ? NdotL : 0.0f;
        float ambient_factor = 0.3f;

        int r = (int)(spheres[obj_index].color.r * ambient_factor + spheres[obj_index].color.r * diffuse_factor);
        int g = (int)(spheres[obj_index].color.g * ambient_factor + spheres[obj_index].color.g * diffuse_factor);
        int b = (int)(spheres[obj_index].color.b * ambient_factor + spheres[obj_index].color.b * diffuse_factor);

        // Clamp to MAX_COLOR
        r = Math.Min(r, Constants.MAX_COLOR);
        g = Math.Min(g, Constants.MAX_COLOR);
        b = Math.Min(b, Constants.MAX_COLOR);

        return r + " " + g + " " + b + " ";
    }
}

public class Vector3{
    public float x, y, z;
    public Vector3(float x, float y, float z){
        this.x = x;
        this.y = y;
        this.z = z;
    }
    public static Vector3 ZERO { get => new Vector3(0, 0, 0); }
    public static Vector3 FORWARD { get => new Vector3(0, 0, 1); }

    public static Vector3 operator*(Vector3 a, float s){
        return new Vector3(a.x * s, a.y * s, a.z * s);
    }
    public static Vector3 operator/(Vector3 a, float s){
        s = 1 / s;
        return a * s;
    }
    public static Vector3 operator+(Vector3 a, Vector3 b){
        return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
    }
    public static Vector3 operator-(Vector3 a, Vector3 b){
        return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
    }
    public static float Dot(Vector3 a, Vector3 b){
        return a.x * b.x + a.y * b.y + a.z * b.z;
    }
    public static float Magnitude(Vector3 a){
        return MathF.Sqrt(a.x * a.x + a.y * a.y + a.z * a.z);
    }
    public static Vector3 Normalize(Vector3 a){
        return a / Magnitude(a);
    }
    public override String ToString(){
        return $"({x}, {y}, {z})";
    }
}

public class Light{
    public Vector3 position;
    public float intensity;

    public Light(Vector3 position, float intensity){
        this.position = position;
        this.intensity = intensity;
    }
}

public class Color{
    public int r, g, b;
    public Color(int r, int g, int b){
        this.r = r;
        this.g = g;
        this.b = b;
    }
    public override string ToString(){
        return r + " " + g + " " + b + " ";
    }
}