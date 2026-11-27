#include "simdjson.h"

#include <cstdint>
#include <cstring>
#include <fstream>
#include <iomanip>
#include <iostream>
#include <stdexcept>
#include <string>
#include <string_view>

using simdjson::dom::element;
using simdjson::dom::element_type;

static void write_text(char tag, std::string_view value) {
    constexpr char digits[] = "0123456789ABCDEF";
    std::cout << tag;
    for (unsigned char octet : value) {
        std::cout << digits[octet >> 4] << digits[octet & 15];
    }
    std::cout << ' ';
}

static void write_value(element value) {
    switch (value.type()) {
    case element_type::ARRAY: {
        auto array = value.get_array().value();
        std::cout << "[ ";
        for (auto item : array) write_value(item);
        std::cout << "] ";
        return;
    }
    case element_type::OBJECT: {
        auto object = value.get_object().value();
        std::cout << "{ ";
        for (auto property : object) {
            write_text('K', property.key);
            write_value(property.value);
        }
        std::cout << "} ";
        return;
    }
    case element_type::STRING:
        write_text('S', value.get_string().value());
        return;
    case element_type::INT64:
        std::cout << 'I' << value.get_int64().value() << ' ';
        return;
    case element_type::UINT64:
        std::cout << 'U' << value.get_uint64().value() << ' ';
        return;
    case element_type::DOUBLE: {
        double number = value.get_double().value();
        uint64_t bits;
        static_assert(sizeof(bits) == sizeof(number));
        std::memcpy(&bits, &number, sizeof(bits));
        std::cout << 'D' << std::hex << std::uppercase << std::setw(16)
                  << std::setfill('0') << bits << std::dec << ' ';
        return;
    }
    case element_type::BOOL:
        std::cout << (value.get_bool().value() ? "true " : "false ");
        return;
    case element_type::NULL_VALUE:
        std::cout << "null ";
        return;
    default:
        throw std::runtime_error("Unexpected number type for the default DOM parser");
    }
}

int main(int argc, char **argv) {
    if (argc != 2) return 2;
    std::ifstream manifest(argv[1]);
    if (!manifest) return 2;
    std::ios::sync_with_stdio(false);
    simdjson::dom::parser parser;
    std::string path;
    while (std::getline(manifest, path)) {
        simdjson::padded_string input;
        if (simdjson::padded_string::load(path).get(input)) {
            std::cerr << "Cannot read fixture " << path << '\n';
            return 2;
        }
        element root;
        if (parser.parse(input).get(root)) {
            std::cout << "!\n";
            continue;
        }
        write_value(root);
        std::cout << '\n';
    }
    return manifest.eof() && std::cout.good() ? 0 : 2;
}
