import cv2
import os
import numpy as np

from Find_Colours import find_all_body_parts
from Find_Angles import find_angles

video = cv2.VideoCapture("Assets/Material/ReferenceVideo.mp4")
#le frames in the video
frames = video.get(cv2.CAP_PROP_FRAME_COUNT)
fps = video.get(cv2.CAP_PROP_FPS)

print(f"Frames: {frames}")
print(f"FPS:{fps}")

try: 
    if not os.path.exists('data'):
        os.makedirs('data')

except OSError:
    print('fejl....')

currentframe = 0 

#show all frames from the video 
#while (True):
#    ret, frame = video.read()

#    if ret:
#        name = '.data/frame' + str(currentframe) + '.jpg'
#        print ('Creating...' + name)

#        cv2.imwrite(name, frame)

#        currentframe +=1
#    else:
#        break

#how to save the frames in file?
#save_path = os.path.join()

while True:
    ret, frame = video.read()

    if not ret:
        break

    frame, points = find_all_body_parts(frame)
    knee_angle, hip_angle = find_angles(points)

    print("KneeAngle:", round(knee_angle,2))
    print("HipAngle:", round(hip_angle,2))

    cv2.imshow("Video", frame)

    if cv2.waitKey(9) & 0xFF == ord('q'):
        break

video.release()
cv2.destroyAllWindows()