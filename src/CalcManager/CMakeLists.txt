cmake_minimum_required(VERSION 3.20)
project(CalcManager VERSION 1.0.0 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

if(APPLE)
  set(CMAKE_CXX_FLAGS "${CMAKE_CXX_FLAGS} -std=c++20 -stdlib=libc++ -Wall -Wextra")
  set(CMAKE_SHARED_LIBRARY_SUFFIX ".dylib")
endif()

add_library(CalcManager SHARED
  CalculatorHistory.cpp
  CalculatorManager.cpp
  ExpressionCommand.cpp
  NumberFormattingUtils.cpp
  UnitConverter.cpp
  CalcManagerWrapper.cpp
  pch.cpp

  CEngine/calc.cpp
  CEngine/CalcUtils.cpp
  CEngine/History.cpp
  CEngine/CalcInput.cpp
  CEngine/Number.cpp
  CEngine/Rational.cpp
  CEngine/RationalMath.cpp
  CEngine/scicomm.cpp
  CEngine/scidisp.cpp
  CEngine/scifunc.cpp
  CEngine/scioper.cpp
  CEngine/sciset.cpp

  Ratpack/basex.cpp
  Ratpack/conv.cpp
  Ratpack/exp.cpp
  Ratpack/fact.cpp
  Ratpack/itrans.cpp
  Ratpack/itransh.cpp
  Ratpack/logic.cpp
  Ratpack/num.cpp
  Ratpack/rat.cpp
  Ratpack/support.cpp
  Ratpack/trans.cpp
  Ratpack/transh.cpp
)

target_include_directories(CalcManager PRIVATE
  ${CMAKE_CURRENT_SOURCE_DIR}
  ${CMAKE_CURRENT_SOURCE_DIR}/Header Files
  ${CMAKE_CURRENT_SOURCE_DIR}/Ratpack
  ${CMAKE_CURRENT_SOURCE_DIR}/../src
)

target_compile_definitions(CalcManager PRIVATE
  _UNICODE
  UNICODE
)

if(APPLE)
  target_compile_options(CalcManager PRIVATE
    -Wno-deprecated-declarations
    -Wno-unknown-warning-option
  )
endif()
