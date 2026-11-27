import math
from BodyParts import BodyPart

def find_angle(angle_point, point_1, point_2):
    vector_1 = point_1[0] - angle_point[0], point_1[1] - angle_point[1]
    vector_2 = point_2[0] - angle_point[0], point_2[1] - angle_point[1]
    #print("Vector 1: ", vector_1, " Vector 2: ", vector_2)

    vector_1_len = math.sqrt(vector_1[0]**2 + vector_1[1]**2)
    vector_2_len = math.sqrt(vector_2[0]**2 + vector_2[1]**2)
    #print("Vector 1 Length: ", vector_1_len, " Vector 2: Length", vector_2_len)

    vector_dot = vector_1[0]*vector_2[0] + vector_1[1]*vector_2[1]
    #print("Vector 1 dot: ", vector_dot)

    angle = math.acos(vector_dot/(vector_1_len*vector_2_len))
    angle = math.degrees(angle)
    #print("angle: " + str(angle))

    return angle

def find_angles(points):
    ankle_point = points[BodyPart.Ankle.value]
    knee_point = points[BodyPart.Knee.value]
    hip_point = points[BodyPart.Hip.value]
    shoulder_point = points[BodyPart.Shoulder.value]

    knee_angle = 0
    hip_angle = 0

    #Check if all points for the knee angle is present
    if ankle_point != None and 0 and knee_point != None and 0 and hip_point != None and 0:
        knee_angle = find_angle(knee_point, hip_point, ankle_point)
    # Check if all points for the hip angle is present
    if shoulder_point != None and 0 and hip_point != None and 0 and knee_point != None and 0:
        hip_angle = find_angle(hip_point, shoulder_point, knee_point)

    return knee_angle, hip_angle