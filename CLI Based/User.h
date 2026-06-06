#ifndef USER_H
#define USER_H

#include <string>
using namespace std;

struct FriendNode {
    string username;
    FriendNode* next;
    
    FriendNode(string uname) : username(uname), next(nullptr) {}
};

class User {
private:
    string username;
    string password;
    string profileInfo;
    FriendNode* friendsHead;

public:
    User(string uname, string pwd);
    ~User();
    
    string getUsername();
    string getProfileInfo();
    void setProfileInfo(string info);
    bool checkPassword(string pwd);
    
    void addFriend(string friendUsername);
    void removeFriend(string friendUsername);
    void displayFriends();
    bool isFriend(string username);
    FriendNode* getFriendsHead();
};

#endif