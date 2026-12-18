import cv2
vid = cv2.VideoCapture("./videos/testIndividual - shoulder.mp4")
frame_count = 0
while True:
    ret, frame = vid.read()
    if not ret:
        print("Video Ended")
        break

    cv2.imshow("frame", frame)
    frame_count += 1
    print(frame_count)
    cv2.waitKey(0)

vid.release()
cv2.destroyAllWindows()
print(frame_count)
