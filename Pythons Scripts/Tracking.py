import cv2
import numpy as np

vid = cv2.VideoCapture(0)

a, b = vid.read()
bb = cv2.selectROI("Frame", b)
bb2 = cv2.selectROI("Frame", b)

shoulder_tracker = cv2.TrackerKCF.create()
shoulder_tracker.init(b, bb)

knee_tracker = cv2.TrackerKCF().create()
knee_tracker.init(b, bb2)


video = cv2.VideoCapture(0)
while True:
    ret, frame = video.read()

    if not ret:
        break


    success, bb = shoulder_tracker.update(frame)
    #print(bb)
    x,y,w,h = bb
    frame = cv2.rectangle(frame, (x, y),
                        (x + w, y + h),
                        (0, 0, 0), 2)

    success2, bb2 = knee_tracker.update(frame)
    print(success2, bb2)
    x2,y2,w2,h2 = bb2
    frame = cv2.rectangle(frame, (x2, y2),
                        (x2 + w2, y2 + h2),
                        (0, 0, 0), 2)
    cv2.imshow('frame', frame)

    if cv2.waitKey(1) & 0xFF == ord('q'):
        break


vid.release()
cv2.destroyAllWindows()