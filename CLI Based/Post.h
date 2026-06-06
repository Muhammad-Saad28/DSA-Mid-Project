#ifndef POST_H
#define POST_H

#include <string>
#include <ctime>
using namespace std;

struct Comment {
    string username;
    string content;
    Comment* next;
    
    Comment(string uname, string cnt) : username(uname), content(cnt), next(nullptr) {}
};

class Post {
private:
    int postId;
    string username;
    string content;
    time_t timestamp;
    int likes;
    Comment* commentsHead;

public:
    Post(int id, string uname, string cnt);
    ~Post();
    
    int getPostId();
    string getUsername();
    string getContent();
    void setContent(string newContent);
    time_t getTimestamp();
    int getLikes();
    Comment* getCommentsHead();
    
    void likePost();
    void unlikePost();  
    void addComment(string username, string comment);
    void displayComments();
    void displayPost();
};

#endif