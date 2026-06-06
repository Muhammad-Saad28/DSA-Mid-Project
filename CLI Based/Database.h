#ifndef DATABASE_H
#define DATABASE_H

#include "User.h"
#include "Post.h"
#include <string>

using namespace std;

const int MAX_USERS = 100;
const int MAX_POSTS = 200;

class Database {
private:
    string filename;

public:
    Database(string fname = "database.txt");
    
    bool saveAll(User* users[], int userCount, Post* posts[], int postCount);
    bool loadAll(User* users[], int& userCount, Post* posts[], int& postCount);
    void initializeDefaultData(User* users[], int& userCount, Post* posts[], int& postCount);
};

#endif